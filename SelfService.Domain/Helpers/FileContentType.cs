namespace SelfService.Domain.Helpers
{
    public static class FileContentType
    {
        public static string GetFileContentType(string type)
        {
            switch (type.ToUpper())
            {
                case "IVBOR":
                case "/9J/4":
                    {
                        return "image/png";
                    }
                case "AAAAF":
                    {
                        return "video/mp4";
                    };
                case "JVBER":
                    {
                        return "application/pdf";

                    }
                default:
                    {
                        return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    };
            }
        }
    }
}
