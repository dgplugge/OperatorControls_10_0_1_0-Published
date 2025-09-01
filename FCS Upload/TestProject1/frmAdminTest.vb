Imports System.Windows.Forms

Imports System

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCSUpload



'''<summary>
'''This is a test class for frmAdminTest and is intended
'''to contain all frmAdminTest Unit Tests
'''</summary>
<TestClass()> _
Public Class frmAdminTest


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
    '''A test for frmAdmin Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub frmAdminConstructorTest()
        Dim target As frmAdmin = New frmAdmin()
        Assert.Inconclusive("TODO: Implement code to verify target")
    End Sub

    '''<summary>
    '''A test for Dispose
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub DisposeTest()
        Dim target As frmAdmin_Accessor = New frmAdmin_Accessor() ' TODO: Initialize to an appropriate value
        Dim disposing As Boolean = False ' TODO: Initialize to an appropriate value
        target.Dispose(disposing)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for InitializeComponent
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub InitializeComponentTest()
        Dim target As frmAdmin_Accessor = New frmAdmin_Accessor() ' TODO: Initialize to an appropriate value
        target.InitializeComponent()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_List
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_ListTest()
        Dim target As frmAdmin_Accessor = New frmAdmin_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_List()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdGlobal_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdGlobal_ClickTest()
        Dim target As frmAdmin_Accessor = New frmAdmin_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdGlobal_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for frmAdmin_Load
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub frmAdmin_LoadTest()
        Dim target As frmAdmin_Accessor = New frmAdmin_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.frmAdmin_Load(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstNCIUsers_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstNCIUsers_SelectedIndexChangedTest()
        Dim target As frmAdmin_Accessor = New frmAdmin_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstNCIUsers_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for GroupBox1
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox1Test()
        Dim target As frmAdmin = New frmAdmin() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox1 = expected
        actual = target.GroupBox1
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdGlobal
    '''</summary>
    <TestMethod()> _
    Public Sub cmdGlobalTest()
        Dim target As frmAdmin = New frmAdmin() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdGlobal = expected
        actual = target.cmdGlobal
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdUserChksum
    '''</summary>
    <TestMethod()> _
    Public Sub cmdUserChksumTest()
        Dim target As frmAdmin = New frmAdmin() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdUserChksum = expected
        actual = target.cmdUserChksum
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstNCIUsers
    '''</summary>
    <TestMethod()> _
    Public Sub lstNCIUsersTest()
        Dim target As frmAdmin = New frmAdmin() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstNCIUsers = expected
        actual = target.lstNCIUsers
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub
End Class
