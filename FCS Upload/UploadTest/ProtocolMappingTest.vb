Imports System.Collections

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCS_Classes



'''<summary>
'''This is a test class for ProtocolMappingTest and is intended
'''to contain all ProtocolMappingTest Unit Tests
'''</summary>
<TestClass()> _
Public Class ProtocolMappingTest


    Private testContextInstance As TestContext

    '''<summary>
    '''Gets or sets the test context which provides
    '''information about and functionality for the current test run.
    '''</summary>
    Public Property TestContext() As TestContext
        Get
            Return testContextInstance
        End Get
        Set(ByVal value As TestContext)
            testContextInstance = Value
        End Set
    End Property

#Region "Additional test attributes"
    '
    'You can use the following additional attributes as you write your tests:
    '
    'Use ClassInitialize to run code before running the first test in the class
    '<ClassInitialize()>  _
    'Public Shared Sub MyClassInitialize(ByVal testContext As TestContext)
    'End Sub
    '
    'Use ClassCleanup to run code after all tests in a class have run
    '<ClassCleanup()>  _
    'Public Shared Sub MyClassCleanup()
    'End Sub
    '
    'Use TestInitialize to run code before running each test
    '<TestInitialize()>  _
    'Public Sub MyTestInitialize()
    'End Sub
    '
    'Use TestCleanup to run code after each test has run
    '<TestCleanup()>  _
    'Public Sub MyTestCleanup()
    'End Sub
    '
#End Region


    '''<summary>
    '''A test for ProtocolMapping Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub ProtocolMappingConstructorTest()
        Dim target As ProtocolMapping = New ProtocolMapping()
        Assert.IsFalse(target.Valid)
    End Sub

    '''<summary>
    '''A test for Header
    '''</summary>
    <TestMethod()> _
    Public Sub HeaderTest()
        Dim target As ProtocolMapping = New ProtocolMapping() ' TODO: Initialize to an appropriate value
        Dim HeadItems As ArrayList = New ArrayList ' TODO: Initialize to an appropriate value
        HeadItems.Add("#eartag")
        HeadItems.Add("#fitc")
        HeadItems.Add("#pb")
        HeadItems.Add("#cy-7")
        HeadItems.Add("#mouse")
        target.Header(HeadItems)

        Assert.IsTrue(target.HeaderMap.Count = 3)
    End Sub

    '''<summary>
    '''A test for ParNames
    '''</summary>
    <TestMethod()> _
    Public Sub ParNamesTest()
        Dim target As ProtocolMapping = New ProtocolMapping() ' TODO: Initialize to an appropriate value
        Dim ParNames As ArrayList = New ArrayList ' TODO: Initialize to an appropriate value
        ParNames.Add("FSS-H")
        ParNames.Add("FITC-H")
        ParNames.Add("PE-H")
        ParNames.Add("CY-7")
        ParNames.Add("GFP")
        target.ParNames(ParNames)
        Assert.IsTrue(target.ParMap.Count = 3)
    End Sub

    '''<summary>
    '''A test for Valid
    '''</summary>
    <TestMethod()> _
    Public Sub ValidTest()
        Dim target As ProtocolMapping = New ProtocolMapping() ' TODO: Initialize to an appropriate value
        Dim HeadItems As ArrayList = New ArrayList ' TODO: Initialize to an appropriate value
        HeadItems.Add("#eartag")
        HeadItems.Add("#fitc")
        HeadItems.Add("#pb")
        HeadItems.Add("#cy7")
        HeadItems.Add("#mouse")
        target.Header(HeadItems)
        Dim ParNames As ArrayList = New ArrayList ' TODO: Initialize to an appropriate value
        ParNames.Add("FSS-H")
        ParNames.Add("FITC-H")
        ParNames.Add("PE-H")
        ParNames.Add("CY-7")
        ParNames.Add("GFP")
        target.ParNames(ParNames)
        Assert.IsTrue(target.Valid)
    End Sub
End Class
