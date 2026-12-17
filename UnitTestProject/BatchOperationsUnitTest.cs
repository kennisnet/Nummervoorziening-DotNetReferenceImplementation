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

namespace UnitTestProject;

using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Demonstrates correct usage of the "Retrieve Batch" operation
/// </summary>
[TestClass]
public class BatchOperationsUnitTest : AbstractUnitTest
{
    private const string InvalidBatchIdentifier = "invalid_batch_identifier";

    /// <summary>
    /// Tests that Nummervoorziening service correctly retrieves generated School IDs.
    /// </summary>
    [TestMethod]
    public void SimpleSubmittingAndRetrievingEckIdBatchTest()
    {     
        // Build a valid Stampseudonym batch to submit
        var listedStampseudonym = new Dictionary<int, string>
        {
            { 1, ValidStudentStampseudonym },
            { 2, ValidTeacherStampseudonym }
        };

        // Submit the batch, and fetch the identifier
        var batchIdentifier = EckIdServiceUtil.SubmitEckIdBatch(listedStampseudonym, ValidChainGuid, ValidSectorGuid);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);
            
        // Test we received two EckIDs in the Success List and compare their contents with the expected values
        Assert.HasCount(2, eckIdBatch.GetSuccessList());
        Assert.AreEqual(ValidStudentEckId, eckIdBatch.GetSuccessList()[1]);
        Assert.AreEqual(ValidTeacherEckId, eckIdBatch.GetSuccessList()[2]);
    }

    /// <summary>
    /// Tests that Nummervoorziening service correctly retrieves generated stampseudonyms.
    /// </summary>
    [TestMethod]
    public void SimpleSubmittingAndRetrievingStampseudonymBatchTest()
    {
        // Build a valid Stampseudonym batch to submit
        var listedHPgn = new Dictionary<int, string>
        {
            { 1, ValidStudentHpgn },
            { 2, ValidTeacherHpgn }
        };

        // Submit the batch, and fetch the identifier
        var batchIdentifier = EckIdServiceUtil.SubmitStampseudonymBatch(listedHPgn);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);

        // Test we received two stampseudonyms in the Success List and compare their contents with the expected values
        Assert.HasCount(2, eckIdBatch.GetSuccessList());
        Assert.AreEqual(ValidStudentStampseudonym, eckIdBatch.GetSuccessList()[1]);
        Assert.AreEqual(ValidTeacherStampseudonym, eckIdBatch.GetSuccessList()[2]);
    }

    /// <summary>
    /// Tests that Nummervoorziening service correctly retrieves failed items.
    /// </summary>
    [TestMethod]
    public void RetrievingBatchWithFailedItemsTest()
    {
        // Build a valid Stampseudonym batch to submit
        var listedStampseudonym = new Dictionary<int, string>
        {
            { 1, InvalidStampseudonym },
            { 2, InvalidStampseudonym }
        };

        // Submit the batch, and fetch the identifier
        var batchIdentifier = EckIdServiceUtil.SubmitEckIdBatch(listedStampseudonym, ValidChainGuid, ValidSectorGuid);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);

        // Test we received two EckIDs in the Failure List and make sure the error message is not null
        Assert.HasCount(2, eckIdBatch.GetFailedList());
        Assert.IsNotNull(eckIdBatch.GetFailedList()[1]);
        Assert.IsNotNull(eckIdBatch.GetFailedList()[2]);
        Assert.IsEmpty(eckIdBatch.GetSuccessList());
    }

    /// <summary>
    /// Tests that Nummervoorziening service correctly retrieves combination of
    /// processed and failed School IDs.
    /// </summary>
    [TestMethod]
    public void RetrievingEckIdBatchWithFailedAndProcessedValues()
    {
        // Build a valid Stampseudonym batch to submit
        var listedStampseudonym = new Dictionary<int, string>
        {
            { 1, ValidStudentStampseudonym },
            { 2, InvalidStampseudonym }
        };

        // Submit the batch, and fetch the identifier
        var batchIdentifier = EckIdServiceUtil.SubmitEckIdBatch(listedStampseudonym, ValidChainGuid, ValidSectorGuid);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);

        // Test we received two EckIDs, one in the Success List and one in the Failure List, 
        // and compare their contents with the expected values. Note that for retrieval from the appropriate Dictionaries
        // the original index is used as key.
        Assert.HasCount(1, eckIdBatch.GetSuccessList());
        Assert.HasCount(1, eckIdBatch.GetFailedList());
        Assert.AreEqual(ValidStudentEckId, eckIdBatch.GetSuccessList()[1]);
        Assert.IsNotNull(eckIdBatch.GetFailedList()[2]);
    }

    /// <summary>
    /// Tests that Nummervoorziening service correctly retrieves combination of
    /// processed and failed stampseudonyms.
    /// </summary>
    [TestMethod]
    public void RetrievingStampseudonymBatchWithFailedAndProcessedValues()
    {
        // Build a valid Stampseudonym batch to submit
        var listedHPgn = new Dictionary<int, string>
        {
            { 1, ValidStudentHpgn },
            { 2, InvalidHpgn }
        };

        // Submit the batch, and fetch the identifier
        var batchIdentifier = EckIdServiceUtil.SubmitStampseudonymBatch(listedHPgn);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);

        // Test we received two stampseudonyms, one in the Success List and one in the Failure List, 
        // and compare their contents with the expected values. Note that for retrieval from the appropriate Dictionaries
        // the original index is used as key.
        Assert.HasCount(1, eckIdBatch.GetSuccessList());
        Assert.HasCount(1, eckIdBatch.GetFailedList());
        Assert.AreEqual(ValidStudentStampseudonym, eckIdBatch.GetSuccessList()[1]);
        Assert.IsNotNull(eckIdBatch.GetFailedList()[2]);
    }

    /// <summary>
    /// Tests that Nummervoorziening service throws error on retrieving School ID batch content two times. A second retrieval of a 
    /// batch is not allowed.
    /// </summary>
    [TestMethod]
    public void RetrieveEckIdBatchTwoTimesTest()
    {
        
        // Build a valid Stampseudonym batch to submit
        var listedStampseudonym = new Dictionary<int, string>
        {
            { 1, ValidStudentStampseudonym },
            { 2, ValidTeacherStampseudonym }
        };

        // Submit the batch, and fetch the identifier
        var batchIdentifier =
            EckIdServiceUtil.SubmitEckIdBatch(listedStampseudonym, ValidChainGuid, ValidSectorGuid);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);
        Assert.HasCount(2, eckIdBatch.GetSuccessList());
        
        Assert.Throws<FaultException>(() =>
        {
            // Retrieve the batch a second time
            EckIdServiceUtil.RetrieveBatch(batchIdentifier);
        });
    }

    /// <summary>
    /// Tests that Nummervoorziening service throws error on retrieving stampseudonym batch content two times. A second retrieval of a 
    /// batch is not allowed.
    /// </summary>
    [TestMethod]
    public void RetrieveStampseudonymBatchTwoTimesTest()
    {
        // Build a valid Stampseudonym batch to submit
        var listedHPgn = new Dictionary<int, string>
        {
            { 1, ValidStudentHpgn },
            { 2, ValidTeacherHpgn }
        };
            
        // Submit the batch, and fetch the identifier
        var batchIdentifier = EckIdServiceUtil.SubmitStampseudonymBatch(listedHPgn);

        // Retrieve the batch
        var eckIdBatch = EckIdServiceUtil.RetrieveBatch(batchIdentifier);
        Assert.HasCount(2, eckIdBatch.GetSuccessList());
            
        Assert.Throws<FaultException>(() =>
        {
            // Retrieve the batch a second time
            EckIdServiceUtil.RetrieveBatch(batchIdentifier);
        });
    }

    /// <summary>
    /// Tests that Nummervoorziening service throws error on retrieving batches with invalid identifiers.
    /// </summary>
    [TestMethod]
    public void RetrieveBatchWithInvalidIdentifier()
    {
        Assert.Throws<FaultException>(() =>
        {
            EckIdServiceUtil.RetrieveBatch(InvalidBatchIdentifier);
        });
    }
}