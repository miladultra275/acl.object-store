using System.Collections.Concurrent;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using OmidBank.Acl.ObjectStore.Core.Contracts.Storage;
using DomainBucketNames = OmidBank.Acl.ObjectStore.Core.Domain.ObjectStoreBucketNames;
using OmidBank.Acl.ObjectStore.Core.Domain;
using OmidBank.Common.Models.Read.Results;
using OmidBank.Services.ObjectStore.Request;
using OmidBank.Services.ObjectStore.Response;

namespace OmidBank.Acl.ObjectStore.Infrastructure.Services;

public sealed class S3ObjectStorageBackend(
    IAmazonS3 client,
    IOptions<ObjectStorageBackendOptions> options) : IObjectStorageBackend
{
    private readonly ObjectStorageBackendOptions _options = options.Value;
    private readonly ConcurrentDictionary<string, byte> _ensuredBuckets = new(StringComparer.Ordinal);

    public async Task<Result<ObjectStorePutResponse>> PutAsync(
        PutObjectStoreRequest request,
        CancellationToken cancellationToken)
    {
        var bucketResult = await ResolveReadyBucketAsync(request.ServiceName, cancellationToken);
        if (!bucketResult.IsSuccess)
            return Result<ObjectStorePutResponse>.Failure(
                bucketResult.Error!.Category,
                bucketResult.Error.Code,
                bucketResult.Error.Message);

        var validation = ValidateKey(request.Key);
        if (validation is not null)
            return validation;

        try
        {
            var bucket = bucketResult.Data!;
            var bytes = Convert.FromBase64String(request.ContentBase64);
            await using var stream = new MemoryStream(bytes, writable: false);
            var response = await client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = bucket,
                Key = request.Key,
                InputStream = stream,
                ContentType = string.IsNullOrWhiteSpace(request.ContentType)
                    ? "application/octet-stream"
                    : request.ContentType,
                AutoCloseStream = false
            }, cancellationToken);

            return Result<ObjectStorePutResponse>.Success(new ObjectStorePutResponse
            {
                Bucket = bucket,
                Key = request.Key,
                ETag = response.ETag,
                SizeBytes = bytes.LongLength
            });
        }
        catch (FormatException)
        {
            return Result<ObjectStorePutResponse>.Failure(
                EErrorCategory.Validation,
                "ObjectStore-ContentInvalid",
                "محتوای فایل نامعتبر است");
        }
        catch (AmazonS3Exception)
        {
            return Result<ObjectStorePutResponse>.Failure(
                EErrorCategory.ExternalService,
                "ObjectStore-PutFailed",
                "ذخیره فایل ناموفق بود");
        }
    }

    public async Task<Result<ObjectStoreGetResponse>> GetAsync(
        GetObjectStoreRequest request,
        CancellationToken cancellationToken)
    {
        var bucketResult = await ResolveReadyBucketAsync(request.ServiceName, cancellationToken);
        if (!bucketResult.IsSuccess)
            return Result<ObjectStoreGetResponse>.Failure(
                bucketResult.Error!.Category,
                bucketResult.Error.Code,
                bucketResult.Error.Message);

        var validation = ValidateKey(request.Key);
        if (validation is not null)
            return Result<ObjectStoreGetResponse>.Failure(
                validation.Error!.Category,
                validation.Error.Code,
                validation.Error.Message);

        try
        {
            var bucket = bucketResult.Data!;
            using var response = await client.GetObjectAsync(bucket, request.Key, cancellationToken);
            await using var memory = new MemoryStream();
            await response.ResponseStream.CopyToAsync(memory, cancellationToken);
            var bytes = memory.ToArray();

            return Result<ObjectStoreGetResponse>.Success(new ObjectStoreGetResponse
            {
                Bucket = bucket,
                Key = request.Key,
                ContentBase64 = Convert.ToBase64String(bytes),
                ContentType = response.Headers.ContentType ?? "application/octet-stream",
                SizeBytes = bytes.LongLength,
                ETag = response.ETag
            });
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return Result<ObjectStoreGetResponse>.Failure(
                EErrorCategory.NotFound,
                "ObjectStore-NotFound",
                "فایل یافت نشد");
        }
        catch (AmazonS3Exception)
        {
            return Result<ObjectStoreGetResponse>.Failure(
                EErrorCategory.ExternalService,
                "ObjectStore-GetFailed",
                "خواندن فایل ناموفق بود");
        }
    }

    public async Task<Result<bool>> DeleteAsync(
        DeleteObjectStoreRequest request,
        CancellationToken cancellationToken)
    {
        var bucketResult = await ResolveReadyBucketAsync(request.ServiceName, cancellationToken);
        if (!bucketResult.IsSuccess)
            return Result<bool>.Failure(
                bucketResult.Error!.Category,
                bucketResult.Error.Code,
                bucketResult.Error.Message);

        var validation = ValidateKey(request.Key);
        if (validation is not null)
            return Result<bool>.Failure(
                validation.Error!.Category,
                validation.Error.Code,
                validation.Error.Message);

        try
        {
            await client.DeleteObjectAsync(bucketResult.Data!, request.Key, cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (AmazonS3Exception)
        {
            return Result<bool>.Failure(
                EErrorCategory.ExternalService,
                "ObjectStore-DeleteFailed",
                "حذف فایل ناموفق بود");
        }
    }

    public Task<Result<ObjectStorePresignResponse>> PresignGetAsync(
        PresignObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        PresignAsync(request, HttpVerb.GET, cancellationToken);

    public Task<Result<ObjectStorePresignResponse>> PresignPutAsync(
        PresignObjectStoreRequest request,
        CancellationToken cancellationToken) =>
        PresignAsync(request, HttpVerb.PUT, cancellationToken);

    private async Task<Result<ObjectStorePresignResponse>> PresignAsync(
        PresignObjectStoreRequest request,
        HttpVerb verb,
        CancellationToken cancellationToken)
    {
        var bucketResult = await ResolveReadyBucketAsync(request.ServiceName, cancellationToken);
        if (!bucketResult.IsSuccess)
            return Result<ObjectStorePresignResponse>.Failure(
                bucketResult.Error!.Category,
                bucketResult.Error.Code,
                bucketResult.Error.Message);

        var validation = ValidateKey(request.Key);
        if (validation is not null)
            return Result<ObjectStorePresignResponse>.Failure(
                validation.Error!.Category,
                validation.Error.Code,
                validation.Error.Message);

        try
        {
            var bucket = bucketResult.Data!;
            var expires = ObjectKey.ClampPresignSeconds(request.ExpiresInSeconds);
            var expiresAt = DateTime.UtcNow.AddSeconds(expires);
            var url = client.GetPreSignedURL(new GetPreSignedUrlRequest
            {
                BucketName = bucket,
                Key = request.Key,
                Verb = verb,
                Expires = expiresAt,
                ContentType = verb == HttpVerb.PUT ? request.ContentType : null
            });

            return Result<ObjectStorePresignResponse>.Success(new ObjectStorePresignResponse
            {
                Bucket = bucket,
                Key = request.Key,
                Url = url,
                ExpiresAtUtc = expiresAt,
                HttpMethod = verb.ToString()
            });
        }
        catch (AmazonS3Exception)
        {
            return Result<ObjectStorePresignResponse>.Failure(
                EErrorCategory.ExternalService,
                "ObjectStore-PresignFailed",
                "صدور لینک موقت ناموفق بود");
        }
    }

    private async Task<Result<string>> ResolveReadyBucketAsync(
        string? serviceName,
        CancellationToken cancellationToken)
    {
        var resolved = TryResolveBucket(serviceName);
        if (!resolved.IsSuccess)
            return resolved;

        var ensure = await EnsureBucketAsync(resolved.Data!, cancellationToken);
        return ensure.IsSuccess ? resolved : ensure;
    }

    private Result<string> TryResolveBucket(string? serviceName)
    {
        if (!DomainBucketNames.HasServiceName(serviceName))
        {
            return Result<string>.Failure(
                EErrorCategory.Validation,
                "ObjectStore-ServiceNameRequired",
                "نام سرویس فراخواننده الزامی است");
        }

        try
        {
            return Result<string>.Success(
                DomainBucketNames.FromService(_options.BucketPrefix, serviceName!));
        }
        catch (ArgumentException)
        {
            return Result<string>.Failure(
                EErrorCategory.Validation,
                "ObjectStore-ServiceNameInvalid",
                "نام سرویس فراخواننده نامعتبر است");
        }
    }

    private async Task<Result<string>> EnsureBucketAsync(string bucket, CancellationToken cancellationToken)
    {
        if (!_options.AutoCreateBucket || _ensuredBuckets.ContainsKey(bucket))
            return Result<string>.Success(bucket);

        try
        {
            try
            {
                await client.GetBucketLocationAsync(bucket, cancellationToken);
            }
            catch (AmazonS3Exception ex) when (
                ex.StatusCode == System.Net.HttpStatusCode.NotFound
                || string.Equals(ex.ErrorCode, "NoSuchBucket", StringComparison.OrdinalIgnoreCase))
            {
                await client.PutBucketAsync(new PutBucketRequest { BucketName = bucket }, cancellationToken);
            }

            _ensuredBuckets[bucket] = 0;
            return Result<string>.Success(bucket);
        }
        catch (AmazonS3Exception ex) when (
            string.Equals(ex.ErrorCode, "BucketAlreadyOwnedByYou", StringComparison.OrdinalIgnoreCase)
            || string.Equals(ex.ErrorCode, "BucketAlreadyExists", StringComparison.OrdinalIgnoreCase))
        {
            _ensuredBuckets[bucket] = 0;
            return Result<string>.Success(bucket);
        }
        catch (AmazonS3Exception)
        {
            return Result<string>.Failure(
                EErrorCategory.ExternalService,
                "ObjectStore-BucketCreateFailed",
                "ایجاد باکت ناموفق بود");
        }
    }

    private Result<ObjectStorePutResponse>? ValidateKey(string? key)
    {
        if (!ObjectKey.IsPresent(key))
        {
            return Result<ObjectStorePutResponse>.Failure(
                EErrorCategory.Validation,
                "ObjectStore-KeyRequired",
                "کلید فایل الزامی است");
        }

        if (!ObjectKey.IsAllowed(key!, _options.AllowedKeyPrefix))
        {
            return Result<ObjectStorePutResponse>.Failure(
                EErrorCategory.Validation,
                "ObjectStore-KeyRejected",
                "کلید فایل مجاز نیست");
        }

        return null;
    }
}
