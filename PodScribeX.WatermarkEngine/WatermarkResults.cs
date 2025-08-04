namespace PodScribeX.WatermarkEngine
{
    public class WatermarkResult
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        public Exception? Exception { get; }

        private WatermarkResult(bool isSuccess, string message, Exception? exception = null)
        {
            IsSuccess = isSuccess;
            Message = message;
            Exception = exception;
        }

        public static WatermarkResult Success(string message) => new(true, message);
        public static WatermarkResult Error(string message, Exception? exception = null) => new(false, message, exception);
    }

    public class BatchWatermarkResult
    {
        public int TotalFiles { get; set; }
        public int ProcessedFiles { get; set; }
        public List<string> SuccessMessages { get; } = new();
        public List<string> ErrorMessages { get; } = new();
        public List<string> ProcessedFilePaths { get; } = new();
        public List<string> ErrorFilePaths { get; } = new();

        public bool HasErrors => ErrorMessages.Any();
        public bool IsCompleteSuccess => ProcessedFiles == TotalFiles && !HasErrors;
        public int FailedFiles => TotalFiles - ProcessedFiles;

        public void AddSuccess(string message, string filePath)
        {
            SuccessMessages.Add(message);
            ProcessedFilePaths.Add(filePath);
        }

        public void AddError(string message, string filePath)
        {
            ErrorMessages.Add(message);
            ErrorFilePaths.Add(filePath);
        }

        public string GetSummary()
        {
            var summary = $"Processed {ProcessedFiles}/{TotalFiles} files successfully";
            if (HasErrors)
            {
                summary += $", {FailedFiles} failed";
            }
            return summary;
        }

        public void PrintResults(Action<string> writeSuccess, Action<string> writeError)
        {
            foreach (var success in SuccessMessages)
            {
                writeSuccess($"✓ {success}");
            }

            foreach (var error in ErrorMessages)
            {
                writeError($"✗ {error}");
            }
        }
    }
}