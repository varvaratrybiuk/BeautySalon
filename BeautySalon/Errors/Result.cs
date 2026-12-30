using System.Diagnostics.CodeAnalysis;

namespace BeautySalon.Errors
{
    public sealed class Result
    {
        [MemberNotNullWhen(false, nameof(Error))]
        public bool IsSuccess { get; }

        public Error? Error { get; }

        private Result(bool isSuccess, Error? error)
        {
            if (isSuccess && error is not null)
                throw new ArgumentException("A successful result cannot have an error.", nameof(error));

            if (!isSuccess && error is null)
                throw new ArgumentNullException(nameof(error), "A failed result must have an error.");

            if (error == Error.None)
                throw new ArgumentException("A failed result must have an error other than Error.None.", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, null);

        public static Result Failure(Error error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new Result(false, error);
        }
    }

    public sealed class Result<TValue>
    {
        [MemberNotNullWhen(false, nameof(Error))]
        [MemberNotNullWhen(true, nameof(Value))]
        public bool IsSuccess { get; }

        public Error? Error { get; }

        public TValue? Value { get; }

        private Result(bool isSuccess, Error? error, TValue? value)
        {
            if (isSuccess && (error is not null || value is null))
                throw new ArgumentException("A successful result must have a value and no error.");

            if (!isSuccess && (error is null || error == Error.None || value is not null))
                throw new ArgumentException("A failed result must have an error and no value.");

            IsSuccess = isSuccess;
            Error = error;
            Value = value;
        }

        public static Result<TValue> Success(TValue value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return new Result<TValue>(true, null, value);
        }

        public static Result<TValue> Failure(Error error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new Result<TValue>(false, error, default);
        }
    }
}
