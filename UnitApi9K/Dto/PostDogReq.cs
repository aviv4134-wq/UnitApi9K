using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.Dto
{
    public class PostDogReq
    {
        public string Name { get; set; } = string.Empty;

       
        public string Breed { get; set; } = string.Empty;

        

        public string MicrochipId { get; set; } = string.Empty;

       
        //לאכוף זמן עבר
        public DateTime DateOfBirth { get; set; }

       
        public string Specialty { get; set; } = string.Empty;

        
        public string Status { get; set; }
    }
}
