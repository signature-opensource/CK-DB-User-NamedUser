namespace CK.IO.User.NamedUser;

public partial interface IUserProfile : Actor.IUserProfile
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
