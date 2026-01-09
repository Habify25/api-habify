namespace Habify.Api.Dtos.Groups;

public class GroupCreateDto
{
    public string Name { get; set; } = null!;   // Group name
    //null forgivin op --> now its null, but it wont be at runtime, it will be assigned a value 
}