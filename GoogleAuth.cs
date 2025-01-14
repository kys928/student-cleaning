using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.PeopleService.v1;
using Google.Apis.Services;
using Google.Apis.Util.Store;


namespace General_Layout
{
    public class GoogleAuth
    {
        private string clientId = "246463347261-mg1adpl0otp17ge8b5suer23iu3a5oo3.apps.googleusercontent.com";
        private string clientSecret = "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";
        private UserCredential credential;
        private string initials;
        private bool loggedin = false;
        private List<string> verifiedEmails;


        public GoogleAuth(string clientId, string clientSecret)
        {
            this.clientId = clientId;
            this.clientSecret = clientSecret;
            verifiedEmails = new List<string>();

        }

        public async Task SignIn()
        {
            try
            {
                if (credential != null && credential.Token != null && !credential.Token.IsStale)
                {
                    MessageBox.Show("You are already signed in.");
                    return;
                }

                string[] scopes = { "profile", "email" };

                var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets
                    {
                        ClientId = clientId,
                        ClientSecret = clientSecret
                    },
                    DataStore = new FileDataStore("GoogleSignInApp.Credentials")
                });

                var codeReceiver = new LocalServerCodeReceiver();
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    new ClientSecrets { ClientId = this.clientId, ClientSecret = this.clientSecret },
                    scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore("GoogleSignInApp.Credentials"),
                    codeReceiver
                );

                loggedin = true;
                var oauthService = new PeopleServiceService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "GoogleSignInApp",
                });
                var profileRequest = oauthService.People.Get("people/me");
                profileRequest.PersonFields = "names";
                var profile = await profileRequest.ExecuteAsync();

                if (profile.Names != null)
                {
                    string fullName = profile.Names[0].DisplayName;
                    string[] nameParts = fullName.Split(' ');
                    initials = nameParts[0].Substring(0, 1) + (nameParts.Length > 1 ? nameParts[1].Substring(0, 1) : string.Empty);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
        public async void SignOut()
        {
            try
            {
                if (credential != null)
                {
                    await credential.RevokeTokenAsync(CancellationToken.None);
                    MessageBox.Show("You have been signed out.");

                    var dataStore = new FileDataStore("GoogleSignInApp.Credentials");
                    await dataStore.ClearAsync();
                    credential = null;
                    loggedin = false;
                }
                else
                {
                    MessageBox.Show("You are not signed in.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error signing out: {ex.Message}");
            }
        }


        public string GetInitials()
        {
            //MessageBox.Show(initials);

            return initials;

        }

        public List<string> GetVerifiedEmails()
        {
            return verifiedEmails;
        }

        public void ClearVerifiedEmails()
        {
            verifiedEmails = new List<string>();
        }

        public bool Logged()
        {
            return loggedin;
        }

        public async Task<string> GetName()
        {
            try
            {
                var oauthService = new PeopleServiceService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "GoogleSignInApp",
                });
                var profileRequest = oauthService.People.Get("people/me");
                profileRequest.PersonFields = "names";
                var profile = await profileRequest.ExecuteAsync();
                if (profile.Names != null)
                {
                    string fullName = profile.Names[0].DisplayName;
                    string[] nameParts = fullName.Split(' ');
                    return nameParts[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex}");

            }
            return "";
        }

        public async Task<string> GetEmail()
        {
            try
            {
                var oauthService = new PeopleServiceService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "GoogleSignInApp",
                });


                var profileRequest = oauthService.People.Get("people/me");
                profileRequest.PersonFields = "emailAddresses";


                var profile = await profileRequest.ExecuteAsync();


                if (profile.EmailAddresses != null && profile.EmailAddresses.Count > 0)
                {
                    var emailAddresses = profile.EmailAddresses[0].Value;

                    return emailAddresses;
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving email: {ex.Message}");
                return null;
            }

        }

    }
}
