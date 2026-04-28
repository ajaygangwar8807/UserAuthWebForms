using MongoDB.Bson;
using MongoDB.Driver;
using System;

public partial class Register : System.Web.UI.Page
{
    protected void RegisterUser(object sender, EventArgs e)
    {
        var collection = DBHelper.GetUserCollection();

        string name = txtName.Text;
        string email = txtEmail.Text;
        string password = txtPassword.Text;

        // Check duplicate email
        var filter = Builders<BsonDocument>.Filter.Eq("Email", email);
        var existingUser = collection.Find(filter).FirstOrDefault();

        if (existingUser != null)
        {
            lblMessage.Text = "Email already exists!";
            return;
        }

        // Hash password
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

        var user = new BsonDocument
        {
            { "Name", name },
            { "Email", email },
            { "PasswordHash", hashedPassword }
        };

        collection.InsertOne(user);

        lblMessage.Text = "Registration Successful!";
    }
}