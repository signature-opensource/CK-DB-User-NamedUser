namespace CK.IO.User.NamedUser;

public partial interface ICreateUserCommand : Actor.ICreateUserCommand
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
