namespace FX_Dtos.Helpers
{
    public class ResponseMessage
    {
        #region constructor
        public ResponseMessage() { }
        #endregion

        #region Properties
        public bool Is_Success { get; set; } = true;
        public int? Status_Code { get; set; } = 200;
        public string? Message { get; set; }
        public object? Data { get; set; }
        #endregion
    }
}
