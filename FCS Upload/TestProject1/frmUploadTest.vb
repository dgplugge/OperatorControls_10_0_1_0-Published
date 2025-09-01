Imports Form_Class

Imports System

Imports System.Windows.Forms

Imports Microsoft.VisualBasic

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCSUpload



'''<summary>
'''This is a test class for frmUploadTest and is intended
'''to contain all frmUploadTest Unit Tests
'''</summary>
<TestClass()> _
Public Class frmUploadTest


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
    '''A test for frmUpload Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub frmUploadConstructorTest()
        Dim target As frmUpload = New frmUpload()
        Assert.Inconclusive("TODO: Implement code to verify target")
    End Sub

    '''<summary>
    '''A test for AuthHand
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub AuthHandTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim info As Object = Nothing ' TODO: Initialize to an appropriate value
        target.AuthHand(info)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Authenticate
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub AuthenticateTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Authenticate()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Change_Status
    '''</summary>
    <TestMethod()> _
    Public Sub Change_StatusTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim onoff As Boolean = False ' TODO: Initialize to an appropriate value
        target.Change_Status(onoff)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Clear_Info
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Clear_InfoTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Clear_Info()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Dispose
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub DisposeTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim disposing As Boolean = False ' TODO: Initialize to an appropriate value
        target.Dispose(disposing)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Evaluate_Path
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Evaluate_PathTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim path As String = String.Empty ' TODO: Initialize to an appropriate value
        target.Evaluate_Path(path)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Get_NCIUsers
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Get_NCIUsersTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim expected As Collection = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Collection
        actual = target.Get_NCIUsers
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for InitializeComponent
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub InitializeComponentTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.InitializeComponent()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ListBox1_DragDrop
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ListBox1_DragDropTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As DragEventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.ListBox1_DragDrop(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ListBox1_DragEnter
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ListBox1_DragEnterTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As DragEventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.ListBox1_DragEnter(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Log_Exper
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Log_ExperTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Log_Exper()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Log_Info
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Log_InfoTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim txt As String = String.Empty ' TODO: Initialize to an appropriate value
        target.Log_Info(txt)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ProcessNewData
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ProcessNewDataTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.ProcessNewData()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ProtocolForm
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ProtocolFormTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.ProtocolForm()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Auth
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_AuthTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Auth()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Exper
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_ExperTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Exper()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_List
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_ListTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_List()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Local
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_LocalTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Local()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Reserve
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_ReserveTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Reserve()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Run
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_RunTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Run()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Status
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_StatusTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Status()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for RenameForm
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub RenameFormTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.RenameForm()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Running_Log
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Running_LogTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim txt As String = String.Empty ' TODO: Initialize to an appropriate value
        target.Running_Log(txt)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for SpawnAuth
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub SpawnAuthTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        target.SpawnAuth()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Start_Log
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Start_LogTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim txt As String = String.Empty ' TODO: Initialize to an appropriate value
        target.Start_Log(txt)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ValidationThread
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ValidationThreadTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim info As Object = Nothing ' TODO: Initialize to an appropriate value
        target.ValidationThread(info)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Waiting
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub WaitingTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim flag As Boolean = False ' TODO: Initialize to an appropriate value
        target.Waiting(flag)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdAdmin_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdAdmin_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdAdmin_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdAuth_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdAuth_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdAuth_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdClear_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdClear_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdClear_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdData_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdData_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdData_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdExit_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdExit_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdExit_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdExper_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdExper_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdExper_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdHelp_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdHelp_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdHelp_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdProtocol_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdProtocol_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdProtocol_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdRefresh_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdRefresh_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdRefresh_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdRename_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdRename_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdRename_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdReport_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdReport_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdReport_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdSettings_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdSettings_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdSettings_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdStore_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdStore_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdStore_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdTransfer_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdTransfer_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdTransfer_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdVantage_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdVantage_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdVantage_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdWatcher_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdWatcher_ClickTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdWatcher_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for flgBackup_CheckedChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub flgBackup_CheckedChangedTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.flgBackup_CheckedChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for flgEmail_CheckedChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub flgEmail_CheckedChangedTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.flgEmail_CheckedChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for frmUpload_Load
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub frmUpload_LoadTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.frmUpload_Load(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstExper_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstExper_SelectedIndexChangedTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstExper_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstFiles_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstFiles_SelectedIndexChangedTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstFiles_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstNCIUsers_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstNCIUsers_SelectedIndexChangedTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstNCIUsers_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstReserve_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstReserve_SelectedIndexChangedTest()
        Dim target As frmUpload_Accessor = New frmUpload_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstReserve_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for AuthState
    '''</summary>
    <TestMethod()> _
    Public Sub AuthStateTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Boolean = False ' TODO: Initialize to an appropriate value
        Dim actual As Boolean
        target.AuthState = expected
        actual = target.AuthState
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for GroupBox1
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox1Test()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox1 = expected
        actual = target.GroupBox1
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for GroupBox2
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox2Test()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox2 = expected
        actual = target.GroupBox2
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for GroupBox3
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox3Test()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox3 = expected
        actual = target.GroupBox3
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for GroupBox4
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox4Test()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox4 = expected
        actual = target.GroupBox4
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdAdmin
    '''</summary>
    <TestMethod()> _
    Public Sub cmdAdminTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdAdmin = expected
        actual = target.cmdAdmin
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdAuth
    '''</summary>
    <TestMethod()> _
    Public Sub cmdAuthTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdAuth = expected
        actual = target.cmdAuth
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdClear
    '''</summary>
    <TestMethod()> _
    Public Sub cmdClearTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdClear = expected
        actual = target.cmdClear
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdData
    '''</summary>
    <TestMethod()> _
    Public Sub cmdDataTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdData = expected
        actual = target.cmdData
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdExit
    '''</summary>
    <TestMethod()> _
    Public Sub cmdExitTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdExit = expected
        actual = target.cmdExit
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdExper
    '''</summary>
    <TestMethod()> _
    Public Sub cmdExperTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdExper = expected
        actual = target.cmdExper
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdHelp
    '''</summary>
    <TestMethod()> _
    Public Sub cmdHelpTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdHelp = expected
        actual = target.cmdHelp
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdProtocol
    '''</summary>
    <TestMethod()> _
    Public Sub cmdProtocolTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdProtocol = expected
        actual = target.cmdProtocol
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdRefresh
    '''</summary>
    <TestMethod()> _
    Public Sub cmdRefreshTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdRefresh = expected
        actual = target.cmdRefresh
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdRename
    '''</summary>
    <TestMethod()> _
    Public Sub cmdRenameTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdRename = expected
        actual = target.cmdRename
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdReport
    '''</summary>
    <TestMethod()> _
    Public Sub cmdReportTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdReport = expected
        actual = target.cmdReport
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdSettings
    '''</summary>
    <TestMethod()> _
    Public Sub cmdSettingsTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdSettings = expected
        actual = target.cmdSettings
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdTransfer
    '''</summary>
    <TestMethod()> _
    Public Sub cmdTransferTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdTransfer = expected
        actual = target.cmdTransfer
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdVantage
    '''</summary>
    <TestMethod()> _
    Public Sub cmdVantageTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdVantage = expected
        actual = target.cmdVantage
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdWatcher
    '''</summary>
    <TestMethod()> _
    Public Sub cmdWatcherTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdWatcher = expected
        actual = target.cmdWatcher
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for fbdData
    '''</summary>
    <TestMethod()> _
    Public Sub fbdDataTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As FolderBrowserDialog = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As FolderBrowserDialog
        target.fbdData = expected
        actual = target.fbdData
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for flgBackup
    '''</summary>
    <TestMethod()> _
    Public Sub flgBackupTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As CheckBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As CheckBox
        target.flgBackup = expected
        actual = target.flgBackup
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for flgEmail
    '''</summary>
    <TestMethod()> _
    Public Sub flgEmailTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As CheckBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As CheckBox
        target.flgEmail = expected
        actual = target.flgEmail
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for flgOverwrite
    '''</summary>
    <TestMethod()> _
    Public Sub flgOverwriteTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As CheckBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As CheckBox
        target.flgOverwrite = expected
        actual = target.flgOverwrite
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblData
    '''</summary>
    <TestMethod()> _
    Public Sub lblDataTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblData = expected
        actual = target.lblData
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblPC
    '''</summary>
    <TestMethod()> _
    Public Sub lblPCTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblPC = expected
        actual = target.lblPC
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblResults
    '''</summary>
    <TestMethod()> _
    Public Sub lblResultsTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblResults = expected
        actual = target.lblResults
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblRun
    '''</summary>
    <TestMethod()> _
    Public Sub lblRunTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblRun = expected
        actual = target.lblRun
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblServer
    '''</summary>
    <TestMethod()> _
    Public Sub lblServerTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblServer = expected
        actual = target.lblServer
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblStatus
    '''</summary>
    <TestMethod()> _
    Public Sub lblStatusTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblStatus = expected
        actual = target.lblStatus
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblVMS
    '''</summary>
    <TestMethod()> _
    Public Sub lblVMSTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblVMS = expected
        actual = target.lblVMS
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstExper
    '''</summary>
    <TestMethod()> _
    Public Sub lstExperTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstExper = expected
        actual = target.lstExper
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstFiles
    '''</summary>
    <TestMethod()> _
    Public Sub lstFilesTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstFiles = expected
        actual = target.lstFiles
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstNCIUsers
    '''</summary>
    <TestMethod()> _
    Public Sub lstNCIUsersTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstNCIUsers = expected
        actual = target.lstNCIUsers
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstReserve
    '''</summary>
    <TestMethod()> _
    Public Sub lstReserveTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstReserve = expected
        actual = target.lstReserve
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for txtLog
    '''</summary>
    <TestMethod()> _
    Public Sub txtLogTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As TextBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As TextBox
        target.txtLog = expected
        actual = target.txtLog
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for waitSpin
    '''</summary>
    <TestMethod()> _
    Public Sub waitSpinTest()
        Dim target As frmUpload = New frmUpload() ' TODO: Initialize to an appropriate value
        Dim expected As SpinningProgress = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As SpinningProgress
        target.waitSpin = expected
        actual = target.waitSpin
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub
End Class
