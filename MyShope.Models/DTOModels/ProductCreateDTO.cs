using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShope.Models.DTOModels
{
    public  class ProductCreateDTO
    {

       
         
            public string Name { get; set; }

            public string Description { get; set; }

       
            public decimal Price { get; set; }

           
            public int CategoryId { get; set; }
            

        
          public IFormFile? PhotoFile { get; set; }
        
    }
}
