namespace Youxel.Dtos.IJusoorMiddelwareRequestAndResponse.IJusoorMiddelwareRequest
{
    public abstract class IJusoorMiddelwareResponse<T_Body>
    {
        public IJusoorMiddelwareResponseHeader header { get; set; }
        public T_Body body { get; set; }
        public IJusoorMiddelwareStatus Status { get; set; }

    }
}