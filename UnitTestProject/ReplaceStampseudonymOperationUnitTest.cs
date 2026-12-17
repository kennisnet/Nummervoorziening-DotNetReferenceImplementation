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

using System.Globalization;
using EckID.SCrypter;

namespace UnitTestProject;

using System;
using System.ServiceModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Demonstrates the correct usage of the "Retrieve EckID" operation
/// </summary>
[TestClass]
public class ReplaceStampseudonymOperationUnitTest : AbstractUnitTest
{
    /// <summary>
    /// Valid hPGN prefix for hPGN new
    /// </summary>
    private const string ValidHpgnNewPrefix = "csharp01";

    /// <summary>
    /// Valid hPGN prefix for hPGN intermediate
    /// </summary>
    private const string ValidHpgnIntermediatePrefix = "csharp02";

    /// <summary>
    /// Valid hPGN prefix for hPGN old
    /// </summary>
    private const string ValidHpgnOldPrefix = "csharp03";

    /// <summary>
    /// Valid value for hPGN new
    /// </summary>
    private static string _validHpgnNew;

    /// <summary>
    /// Valid value for hPGN intermediate
    /// </summary>
    private static string _validHpgnIntermediate;

    /// <summary>
    /// Valid value for hPGN old 
    /// </summary>
    private static string _validHpgnOld;

    /// <summary>
    /// Sequence counter
    /// </summary>
    private static int _sequenceCounter;
        
    /// <summary>
    /// Get a unique sequential number
    /// </summary>
    /// <returns>The next available number</returns>
    private static int GetSequentialNumber()
    {
        return _sequenceCounter++;
    }

    /// <summary>
    /// Setup a valid hpgn. For this test, the PGN is extended with a sequential number and a date string. This is for 
    /// demonstration purpose only! On production environment, only PGN with no extensions should be used as the input 
    /// for the Scrypt operation.
    /// </summary>
    [TestInitialize]
    public void SetupValidHpgn()
    {
        _validHpgnNew = ScryptUtil.GenerateHexHash(ValidHpgnNewPrefix + GetSequentialNumber() + 
                                                   DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
        _validHpgnIntermediate = ScryptUtil.GenerateHexHash(ValidHpgnIntermediatePrefix + GetSequentialNumber() +
                                                            DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
        _validHpgnOld = ScryptUtil.GenerateHexHash(ValidHpgnOldPrefix + GetSequentialNumber() + 
                                                   DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Tests that Nummervoorziening service throws error on invalid new HPgn.
    /// </summary>
    [TestMethod]
    public void ReplaceStampseudonymInvalidNewHpgnTest()
    {
        Assert.Throws<FaultException>(() =>
        {
            EckIdServiceUtil.ReplaceStampseudonym(InvalidHpgn, _validHpgnOld, null);
        });
    }

    /// <summary>
    /// Tests that Nummervoorziening service throws error on invalid old HPgn.
    /// </summary>
    [TestMethod]
    public void ReplaceStampseudonymInvalidOldHpgnTest()
    {
        Assert.Throws<FaultException>(() =>
        {
            EckIdServiceUtil.ReplaceStampseudonym(_validHpgnNew, InvalidHpgn, null);
        });
    }

    /// <summary>
    /// Tests the Substitution functionality based on the output of the
    /// generate stampseudonym functionality. In this case, the substitution
    /// should be active immediately
    /// </summary>
    [TestMethod]
    public void ReplaceStampseudonymNowTest()
    {
        // Use the initial dataset to retrieve the stampseudonym
        var initialStampseudonym = EckIdServiceUtil.GenerateStampseudonym(_validHpgnOld);

        // Submit the substitution
        var processedStampseudonym = EckIdServiceUtil.ReplaceStampseudonym(_validHpgnNew, _validHpgnOld, null);

        // Retrieve the stampseudonym based on the new Hpgn, and check the result
        var finalStampseudonym = EckIdServiceUtil.GenerateStampseudonym(_validHpgnNew);

        // Assert that the stampseudonym retrieved from the Replace Stampseudonym operation is correct
        Assert.AreEqual(initialStampseudonym, processedStampseudonym);

        // Assert that the stampseudonym retrieved based on the new Hpgn equals the old Hpgn
        Assert.AreEqual(initialStampseudonym, finalStampseudonym);
    }

    /// <summary>
    /// Tests the Substitution functionality based on the output of the retrieve stampseudonym functionality. In this case,
    /// a substitution is submitted to substitution hpgn intermediate to hpgn old, and a second substitution from hpgn new
    /// to hpgn intermediate. The last substitution should give back hpgn old instead of hpgn intermediate, also when
    /// retrieving the Eck Id based on hpgn new.
    /// </summary>
    [TestMethod]
    public void ReplaceStampseudonymWithIntermediateTest()
    {
        // Use the datasets to retrieve the stampseudonym before substituting
        var oldStampseudonym = EckIdServiceUtil.GenerateStampseudonym(_validHpgnOld);

        // Submit the substitutions
        var stampseudonymFirstSubstitution = EckIdServiceUtil.ReplaceStampseudonym(_validHpgnIntermediate,
            _validHpgnOld, null);
        var stampseudonymSecondSubstitution = EckIdServiceUtil.ReplaceStampseudonym(_validHpgnNew,
            _validHpgnIntermediate, null);

        // Retrieve the stampseudonym based on the new Hpgn, and check the result
        var finalStampseudonym = EckIdServiceUtil.GenerateStampseudonym(_validHpgnNew);

        // Assert that the stampseudonym retrieved from the first Replace Stampseudonym operation is correct
        Assert.AreEqual(oldStampseudonym, stampseudonymFirstSubstitution);

        // Assert that the stampseudonym retrieved from the second Replace Stampseudonym operation is correct
        Assert.AreEqual(oldStampseudonym, stampseudonymSecondSubstitution);

        // Assert that he stampseudonym retrieved based on the new Hpgn equals the old Hpgn
        Assert.AreEqual(oldStampseudonym, finalStampseudonym);
    }

    /// <summary>
    /// Tests the Substitution functionality based on the output of the retrieve
    /// Stampseudonym functionality. In this case, the substitution should not be
    /// active immediately.
    /// </summary>
    [TestMethod]
    public void ReplaceStampseudonymFutureTest()
    {
        // Use the future Hpgn to retrieve the stampseudonym based on the new Hpgn
        var newStampseudonym = EckIdServiceUtil.GenerateStampseudonym(_validHpgnNew);

        // Set the effectuation date to a moment in the future
        var effectuationDate = DateTime.Now.AddYears(1);

        // Submit the substitution
        var processedStampseudonym = EckIdServiceUtil.ReplaceStampseudonym(_validHpgnNew, _validHpgnOld, effectuationDate);

        // Retrieve the stampseudonym based on the new Hpgn, and check the result
        var finalStampseudonym = EckIdServiceUtil.GenerateStampseudonym(_validHpgnNew);

        // Assert that the stampseudonym retrieved from the Replace Stampseudonym operation is correct
        Assert.AreEqual(newStampseudonym, processedStampseudonym);

        // Assert that the stampseudonym retrieved based on the new Hpgn equals the original value (thus not being substituted)
        Assert.AreEqual(newStampseudonym, finalStampseudonym);
    }
}