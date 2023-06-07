namespace Youxel.Dtos.IJusoorMiddelwareRequestAndResponse.IJusoorMiddelwareRequest
{
    public abstract class IJusoorMiddlewareRequest<T_Body>
    {
        public IJusoorMiddelwareRequestHeader header { get; set; }
        public T_Body body { get; set; }

    }
}