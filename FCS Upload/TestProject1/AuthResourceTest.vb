Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCSUpload



'''<summary>
'''This is a test class for AuthResourceTest and is intended
'''to contain all AuthResourceTest Unit Tests
'''</summary>
<TestClass()> _
Public Class AuthResourceTest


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
    '''A test for AuthResource Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub AuthResourceConstructorTest()
        Dim path As String = String.Empty ' TODO: Initialize to an appropriate value
        Dim target As AuthResource = New AuthResource(path)
        Assert.Inconclusive("TODO: Implement code to verify target")
    End Sub

    '''<summary>
    '''A test for NCI_Auth
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub NCI_AuthTest()
        Dim param0 As PrivateObject = Nothing ' TODO: Initialize to an appropriate value
        Dim target As AuthResource_Accessor = New AuthResource_Accessor(param0) ' TODO: Initialize to an appropriate value
        target.NCI_Auth()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ValidationThread
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ValidationThreadTest()
        Dim param0 As PrivateObject = Nothing ' TODO: Initialize to an appropriate value
        Dim target As AuthResource_Accessor = New AuthResource_Accessor(param0) ' TODO: Initialize to an appropriate value
        target.ValidationThread()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for DataServer
    '''</summary>
    <TestMethod()> _
    Public Sub DataServerTest()
        Dim path As String = String.Empty ' TODO: Initialize to an appropriate value
        Dim target As AuthResource = New AuthResource(path) ' TODO: Initialize to an appropriate value
        Dim actual As Object
        actual = target.DataServer
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for ListenerThread
    '''</summary>
    <TestMethod()> _
    Public Sub ListenerThreadTest()
        Dim path As String = String.Empty ' TODO: Initialize to an appropriate value
        Dim target As AuthResource = New AuthResource(path) ' TODO: Initialize to an appropriate value
        Dim actual As Object
        actual = target.ListenerThread
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for Validated
    '''</summary>
    <TestMethod()> _
    Public Sub ValidatedTest()
        Dim path As String = String.Empty ' TODO: Initialize to an appropriate value
        Dim target As AuthResource = New AuthResource(path) ' TODO: Initialize to an appropriate value
        Dim actual As Boolean
        actual = target.Validated
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub
End Class
