namespace OrganicProductsProject1.Models
{
    public class RegistrationClass
    {
        
        public int USERID { get; set; }

        public string NAME { get; set; }

        public string EMAIL { get; set; }

        public string PASSWARD { get; set; }

        public string MOBILENUMBER { get; set; }
        public  int  ROLE { get; set; } = 0;
    }
}

