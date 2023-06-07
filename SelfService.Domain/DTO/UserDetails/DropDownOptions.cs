namespace SelfService.Domain.DTO.UserDetails
{
    public class DropDownOptions
    {
        public string key { get; set; }
        public string label { get; set; }
        public object data { get; set; }
    }

    public class DropDownOptions<T>
    {
        public string key { get; set; }
        public string label { get; set; }
        public T data { get; set; }
    }

    public class datum
    {
        public string key { get; set; }
        public string value { get; set; }
    }
}
