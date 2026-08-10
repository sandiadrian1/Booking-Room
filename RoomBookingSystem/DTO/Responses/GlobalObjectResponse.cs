namespace RoomBookingSystem.DTO.Responses
{
    public class GlobalObjectResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static GlobalObjectResponse Ok(string message)
        {
            return new GlobalObjectResponse 
            { 
                Success = true, 
                Message = message 
            };
        }

        public static GlobalObjectResponse Fail(string message)
        {
            return new GlobalObjectResponse 
            { 
                Success = false, 
                Message = message
            };
        }
    }
}
