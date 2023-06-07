namespace SelfService.Integration.Repositories.OracleRepository.Dtos.Response
{
    public class OracleCommonResponse
    {
        public Result Result { get; set; }
        public string Error { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
        public string MessageCode { get; set; }
        public int Count { get; set; }
    }

    public class Result
    {
        public object Data { get; set; }
    }
}
