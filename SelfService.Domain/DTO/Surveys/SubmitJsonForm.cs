namespace SelfService.Domain.DTO.Surveys
{
    public class SubmitJsonForm
    {
        public JsonForm[] Questions { get; set; }
    }

    public class JsonForm
    {
        public string text { get; set; }
        public bool required { get; set; }
        public string type { get; set; }
        public bool ratingForService { get; set; }
        public string value { get; set; }
        public int limit { get; set; }
        public int serviceLimit { get; set; }
        public int gaztLimit { get; set; }
        public OptionsArray[] options { get; set; }

    }

    public class OptionsArray
    {
        public string name { get; set; }
        public bool active { get; set; }
        public string id { get; set; }
    }
}
