using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.Runtime.EventStreams.Internal;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace loadSnips;

public class EpisodeData
{
    public long TrackId { get; set; }
    public string EpisodeUrl { get; set; }
    public string TrackName { get; set; }
    public string CollectionName { get; set; }
    public string ArtworkUrl { get; set; }

    public EpisodeData(long trackId, string episodeUrl, string trackName, string collectionName, string artworkUrl)
    {
        TrackId = trackId;
        EpisodeUrl = episodeUrl;
        TrackName = trackName;
        CollectionName = collectionName;
        ArtworkUrl = artworkUrl;
    }
}

public class SnipData
{
    public string Id { get; set; }
    public string TrackId { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public EpisodeData? EpisodeData { get; set; }
    public string LastModified { get; set; }
    public string StorageKey { get; set; }
    public string UserId { get; set; }

    public SnipData()
    {
        Id = string.Empty;
        TrackId = string.Empty;
        StartTime = string.Empty;
        EndTime = string.Empty;
        EpisodeData = null;
        LastModified = string.Empty;
        StorageKey = string.Empty;
        UserId = string.Empty;
    }

    public SnipData(string id, string trackId, string startTime, string endTime, EpisodeData episodeData, string lastModified, string storageKey, string userId)
    {
        Id = id;
        TrackId = trackId;
        StartTime = startTime;
        EndTime = endTime;
        EpisodeData = episodeData;
        LastModified = lastModified;
        StorageKey = storageKey;
        UserId = userId;
    }
}

public class Function
{

    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="input">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
    public async Task<string> FunctionHandler(object input, ILambdaContext context)
    {
        var client = new AmazonDynamoDBClient();

        AWSConfigsDynamoDB.Context.TypeMappings[typeof(SnipData)] = new Amazon.Util.TypeMapping(typeof(SnipData), "SnipData");
        var request = new GetItemRequest
        {
            TableName = "SnipData",
            Key = new Dictionary<string, AttributeValue>()
                {{ "id", new AttributeValue {
                   S = "232423"
                  }},
                //{ "userId", new AttributeValue {
                //   S = "smsawani@gmail.com"
                //  }}
            },
            ProjectionExpression = "id, userId, endTime",
            ConsistentRead = true
        };

        var response = await client.GetItemAsync(request);

        string output = "";
        foreach (var attribute in response.Item)
        {
            output += $"Key: {attribute.Key}, Value: {attribute.Value.S}\n";        
        }

        return output;
    }
}
