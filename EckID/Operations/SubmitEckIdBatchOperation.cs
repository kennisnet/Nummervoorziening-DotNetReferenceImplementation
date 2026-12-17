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

using System.Collections.Generic;

/// <summary>
/// This class reflects the SubmitEckIDBatch operation of the Nummervoorziening service
/// </summary>
public class SubmitEckIdBatchOperation
{
    /// <summary>
    /// The EckID object for communication with the service
    /// </summary>
    private readonly EckIDPortClient _eckIdClient;

    /// <summary>
    /// The actual Submit Eck Id Batch Request object
    /// </summary>
    private readonly SubmitEckIdBatchRequest _submitEckIdBatchRequest = new();

    /// <summary>
    /// The wrapper class containing the request to be send to the service
    /// </summary>
    private readonly submitEckIdBatchRequest1 _submitEckIdBatchRequestWrapper = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitEckIdBatchOperation" /> class with a reference to the ShoolIDClient proxy class
    /// </summary>
    /// <param name="eckIdClient">An initialized EckIDPortClient proxy class</param>
    public SubmitEckIdBatchOperation(EckIDPortClient eckIdClient)
    {
        _eckIdClient = eckIdClient;
    }

    /// <summary>
    /// Translates the Dictionary to a ListedStampseudonym array and submits it to the Nummervoorziening service. The Batch Identifier is
    /// returned as a String if the submitting succeeded.
    /// </summary>
    /// <param name="listedStampseudonym">A list of indexed stampseudonym for which a School ID is requested</param>
    /// <param name="chainGuid">A valid chain id</param>
    /// <param name="sectorGuid">A valid sector id</param>
    /// <returns>If successful, a String containing the Batch Identifier</returns>
    public string SubmitEckIdBatch(Dictionary<int, string> listedStampseudonym, string chainGuid, string sectorGuid)
    {
        var stampseudonymList = new List<ListedStampseudonym>();

        // Loop through the Dictionary to convert its contents to a ListedStampseudonym array
        foreach (var entry in listedStampseudonym)
        {
            var currListedStampseudonym = new ListedStampseudonym();
            var currStampseudonym = new Stampseudonym();
                
            currListedStampseudonym.index = entry.Key;
            currStampseudonym.Value = entry.Value;
            currListedStampseudonym.stampseudonym = currStampseudonym;
            stampseudonymList.Add(currListedStampseudonym);
        }

        // Create the Request
        _submitEckIdBatchRequest.chainId = chainGuid;
        _submitEckIdBatchRequest.sectorId = sectorGuid;
        _submitEckIdBatchRequest.stampseudonymList = [.. stampseudonymList];
        _submitEckIdBatchRequestWrapper.submitEckIdBatchRequest = _submitEckIdBatchRequest;

        // Submit the Request and fetch the Response
        var submitEckIdBatchResponseWrapper = _eckIdClient.submitEckIdBatch(_submitEckIdBatchRequestWrapper);

        // Unwrap the Response and return the Batch Identifier
        var submitEckIdBatchResponse = submitEckIdBatchResponseWrapper.submitBatchResponse;

        return submitEckIdBatchResponse.batchIdentifier.Value;
    }
}