namespace Youxel.Dtos.RequestAndResponse
{
    public class GenericGlobalResponse<T> : GlobalResponse
    {
        public new Result<T> Result { get; set; }
    }

    public class Result<T>
    {
        public T Data { get; set; }
    }
}
