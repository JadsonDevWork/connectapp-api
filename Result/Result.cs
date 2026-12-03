namespace Results
{
    public class Result<T>
    {
        public bool Success { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public T? Data { get; private set; }
        public List<string> Errors { get; private set; } = [];

        private Result() { }

        // Sucesso sem valor (ex: Update, Delete)
        public static Result<T> Ok(string message = "")
            => new() { Success = true, Message = message };

        // Sucesso com valor
        public static Result<T> Ok(T data, string message = "")
            => new() { Success = true, Data = data, Message = message };

        // Falha sem payload
        public static Result<T> Failure(string message, params string[] errors)
            => new()
            {
                Success = false,
                Message = message,
                Errors = errors?.ToList() ?? []
            };

        // Falha com payload (caso precise)
        public static Result<T> Failure(T data, string message, params string[] errors)
            => new()
            {
                Success = false,
                Data = data,
                Message = message,
                Errors = errors?.ToList() ?? []
            };
    }
}

