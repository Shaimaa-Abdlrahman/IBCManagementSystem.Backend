namespace Application.Common.Models
{
    public class Result
    {
        internal Result(bool succeeded, IEnumerable<string> errors, bool? needNewToken = false)
        {
            Succeeded = succeeded;
            Errors = errors.ToArray();
            NeedNewToken = needNewToken;
        }

        public bool Succeeded { get; init; }

        public string[] Errors { get; init; }

        public bool? NeedNewToken { get; init; }

        public static Result Success(bool? needNewToken = false)
        {
            return new Result(true, Array.Empty<string>(), needNewToken);
        }

        public static Result Failure(IEnumerable<string> errors)
        {
            return new Result(false, errors);
        }
    }
}
