using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Habify.Api.Dtos.Groups;
using Habify.Api.Dtos.UserGroups;
using Habify.Api.Services.Interfaces; //this will change based on the layers we decide to use


namespace Habify.Api.Controllers
{
    [ApiController]
    [Route("api/v1/groups")] 
    //its important to version your api, so v1 stands for version 1
    //with versioning, you can make changes to your api in the future without breaking existing clients
    public class GroupsController : ControllerBase
    {
       
    }
}