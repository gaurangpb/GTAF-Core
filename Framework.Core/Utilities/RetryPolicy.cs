using Polly;
using Polly.Retry;
using OpenQA.Selenium;

namespace Framework.Core.Utilities;

public static class RetryPolicyHelper
{
    public static Polly.Retry.RetryPolicy<T> CreateRetryPolicy<T>(int maxAttempts = 3, int delayMs = 1000) where T : Exception
    {
        var policy = Policy
            .Handle<T>()
            .WaitAndRetry(
                maxAttempts,
                retryAttempt => TimeSpan.FromMilliseconds(delayMs * retryAttempt),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // Log retry if needed
                });
        return policy as Polly.Retry.RetryPolicy<T> ?? throw new InvalidOperationException("Failed to create retry policy");
    }

    public static Polly.Retry.RetryPolicy CreateSeleniumRetryPolicy(int maxAttempts = 3, int delayMs = 1000)
    {
        return Policy
            .Handle<StaleElementReferenceException>()
            .Or<NoSuchElementException>()
            .Or<ElementNotInteractableException>()
            .WaitAndRetry(
                maxAttempts,
                retryAttempt => TimeSpan.FromMilliseconds(delayMs * retryAttempt),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // Log retry if needed
                });
    }

    public static async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> action, int maxAttempts = 3, int delayMs = 1000)
    {
        var policy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                maxAttempts,
                retryAttempt => TimeSpan.FromMilliseconds(delayMs * retryAttempt));
        return await policy.ExecuteAsync(action);
    }

    public static T ExecuteWithRetry<T>(Func<T> action, int maxAttempts = 3, int delayMs = 1000)
    {
        var policy = Policy
            .Handle<Exception>()
            .WaitAndRetry(
                maxAttempts,
                retryAttempt => TimeSpan.FromMilliseconds(delayMs * retryAttempt));
        return policy.Execute(action);
    }
}

