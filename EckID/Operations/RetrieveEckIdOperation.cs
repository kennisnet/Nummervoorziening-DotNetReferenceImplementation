#region License
/*
Copyright 2016, Stichting Kennisnet

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/
#endregion

namespace EckID.Operations;

/// <summary>
/// This class reflects the RetrieveEckID operation of the Nummervoorziening service
/// </summary>
public class RetrieveEckIdOperation
{
    /// <summary>
    /// The EckID object for communication with the service
    /// </summary>
    private readonly EckIDPortClient _eckIdClient;

    /// <summary>
    /// The actual Retrieve Eck Id Request object
    /// </summary>
    private readonly RetrieveEckIdRequest _retrieveEckIdRequest = new();

    /// <summary>
    /// The wrapper class containing the request to be sent to the service
    /// </summary>
    private readonly retrieveEckIdRequest1 _retrieveEckIdRequestWrapper = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="RetrieveEckIdOperation" /> class with a reference to the SchoolIDClient proxy class
    /// </summary>
    /// <param name="eckIdClient">An initialized EckIDPortClient proxy class</param>
    public RetrieveEckIdOperation(EckIDPortClient eckIdClient)
    {
        _eckIdClient = eckIdClient;
    }

    /// <summary>
    /// Provides the parameters as a RetrieveEckIDRequest to the Nummervoorziening service, fetches the RetrieveEckIDResponse and returns the ECK ID.
    /// </summary>
    /// <param name="stampseudonym">The Stampseudonym</param>
    /// <param name="chainGuid">A valid chain id</param>
    /// <param name="sectorGuid">A valid sector id</param>
    /// <returns>The generated School ID</returns>
    public string GetEckId(string stampseudonym, string chainGuid, string sectorGuid)
    {
        var stampseudonymWrapped = new Stampseudonym
        {
            Value = stampseudonym
        };

        _retrieveEckIdRequest.stampseudonym = stampseudonymWrapped;
        _retrieveEckIdRequest.chainId = chainGuid;
        _retrieveEckIdRequest.sectorId = sectorGuid;
        _retrieveEckIdRequestWrapper.retrieveEckIdRequest = _retrieveEckIdRequest;

        var retrieveEckIdResponseWrapper = _eckIdClient.retrieveEckId(_retrieveEckIdRequestWrapper);
        var retrieveEckIdResponse = retrieveEckIdResponseWrapper.retrieveEckIdResponse;

        var eckId = retrieveEckIdResponse.eckId;

        return eckId.Value;
    }
}