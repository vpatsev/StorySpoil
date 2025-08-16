using NuGet.Frameworks;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoil.Models;
using System.Net;
using System.Text.Json;

namespace StorySpoil
{
    [TestFixture]
    public class StoryTests
    {
        private RestClient client;
        private static string createdStoryId;
        private static string baseURL = "https://d3s5nxhwblsjbi.cloudfront.net";

        [OneTimeSetUp]
        public void Setup()
        {
          
            string token = GetJwtToken("banks1912", "123456");

        
            var options = new RestClientOptions(baseURL)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

   
        private string GetJwtToken(string username, string password)
        {
            var loginClient = new RestClient(baseURL);

            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { username, password });

            var response = loginClient.Execute(request);

            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            return json.GetProperty("accessToken").GetString();
        }

        [Test, Order(1)]
        public void CreateStory_ShouldReturnCreated()
        {
            var story = new
            {
                Title = "New Story",
                Description = "This is new story",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create",Method.Post);
            request.AddJsonBody(story);
            var response = client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var createResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            createdStoryId = json.GetProperty("storyId").GetString();
            Assert.That(createResponse.Msg, Is.EqualTo("Successfully created!"));
            Assert.That(createdStoryId, Is.Not.Null.And.Not.Empty);
        }



        [Test, Order(2)]
        public void EditStory_ShouldReturnSuccess()
        {
            var updatedStory = new StoryDTO
            {
                Title = "Updated Story",
                Description = "Updated description",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{createdStoryId}", Method.Put);
            request.AddJsonBody(updatedStory);

            var response = client.Execute(request);
            Assert.AreEqual(200, (int)response.StatusCode);

            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.AreEqual("Successfully edited", apiResponse.Msg);
        }

        [Test, Order(3)]
        public void GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);
            var response = client.Execute(request);
            Assert.AreEqual(200, (int)response.StatusCode);

            var stories = JsonSerializer.Deserialize<List<StoryDTO>>(response.Content);
            Assert.IsNotNull(stories);
            Assert.IsNotEmpty(stories);
        }

        [Test, Order(4)]
        public void DeleteStory_ShouldReturnSuccess()
        {
            var request = new RestRequest($"/api/Story/Delete/{createdStoryId}", Method.Delete);
            var response = client.Execute(request);
            Assert.AreEqual(200, (int)response.StatusCode);

            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.AreEqual("Deleted successfully!", apiResponse.Msg);
        }

        [Test, Order(5)]
        public void CreateStory_MissingRequiredFields_ShouldReturnBadRequest()
        {
            var incompleteStory = new StoryDTO
            {
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(incompleteStory);

            var response = client.Execute(request);
            Assert.AreEqual(400, (int)response.StatusCode);
        }

        [Test, Order(6)]
        public void EditNonExistingStory_ShouldReturnNotFound()
        {
            var updatedStory = new StoryDTO
            {
                Title = "NonExisting",
                Description = "No description",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Edit/invalid-id", Method.Put);
            request.AddJsonBody(updatedStory);

            var response = client.Execute(request);
            Assert.AreEqual(404, (int)response.StatusCode);

            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.AreEqual("No spoilers...", apiResponse.Msg);
        }

        [Test, Order(7)]
        public void DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Story/Delete/invalid-id", Method.Delete);
            var response = client.Execute(request);
            Assert.AreEqual(400, (int)response.StatusCode);

            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.AreEqual("Unable to delete this story spoiler!", apiResponse.Msg);

           
            }
        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }
    }
}





 