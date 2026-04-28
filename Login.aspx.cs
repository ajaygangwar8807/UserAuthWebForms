using MongoDB.Bson;
using MongoDB.Driver;
using System;

public partial class Login : System.Web.UI.Page
{
    protected void LoginUser(object sender, EventArgs e)
    {
        var collection = DBHelper.GetUserCollection();

        string email = txtEmail.Text;
        string password = txtPassword.Text;

        var filter = Builders<BsonDocument>.Filter.Eq("Email", email);
        var user = collection.Find(filter).FirstOrDefault();

        if (user != null)
        {
            string storedHash = user["PasswordHash"].AsString;

            if (BCrypt.Net.BCrypt.Verify(password, storedHash))
            {
                Session["User"] = email;
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid Password!";
            }
        }
        else
        {
            lblMessage.Text = "User not found!";
        }
    }
}