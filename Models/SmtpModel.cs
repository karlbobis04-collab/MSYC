#nullable disable
namespace MYSC.Models
{
    
    public partial class SmtpModel
    {
      
        public string Smtp_Host { get; set; }
        public string Smtp_Port { get; set; }
        public string Smtp_Email { get; set; }
        public string Smtp_Password { get; set; }
        public string To_Email { get; set; }
        public string From_Email { get; set; }
        public string From_Name { get; set; }
    }
}
