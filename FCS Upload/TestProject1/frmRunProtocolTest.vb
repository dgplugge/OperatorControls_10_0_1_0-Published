Imports Form_Class

Imports System.Windows.Forms

Imports System

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCSUpload



'''<summary>
'''This is a test class for frmRunProtocolTest and is intended
'''to contain all frmRunProtocolTest Unit Tests
'''</summary>
<TestClass()> _
Public Class frmRunProtocolTest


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
    '''A test for frmRunProtocol Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub frmRunProtocolConstructorTest()
        Dim target As frmRunProtocol = New frmRunProtocol()
        Assert.Inconclusive("TODO: Implement code to verify target")
    End Sub

    '''<summary>
    '''A test for Dispose
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub DisposeTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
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
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        target.InitializeComponent()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for ProtocolScan
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub ProtocolScanTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim expected As Boolean = False ' TODO: Initialize to an appropriate value
        Dim actual As Boolean
        actual = target.ProtocolScan
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for Reflect_Protocols
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_ProtocolsTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Protocols()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for VerifyCache
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub VerifyCacheTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim expected As Boolean = False ' TODO: Initialize to an appropriate value
        Dim actual As Boolean
        actual = target.VerifyCache
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdClose_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdClose_ClickTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdClose_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdEdit_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdEdit_ClickTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdEdit_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdMerge_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdMerge_ClickTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdMerge_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdVerify_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdVerify_ClickTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdVerify_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for frmProcess_Load
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub frmProcess_LoadTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.frmProcess_Load(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstProtocols_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstProtocols_SelectedIndexChangedTest()
        Dim target As frmRunProtocol_Accessor = New frmRunProtocol_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstProtocols_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for GroupBox3
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox3Test()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox3 = expected
        actual = target.GroupBox3
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for ProgressSave
    '''</summary>
    <TestMethod()> _
    Public Sub ProgressSaveTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As SpinningProgress = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As SpinningProgress
        target.ProgressSave = expected
        actual = target.ProgressSave
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdClose
    '''</summary>
    <TestMethod()> _
    Public Sub cmdCloseTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdClose = expected
        actual = target.cmdClose
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdEdit
    '''</summary>
    <TestMethod()> _
    Public Sub cmdEditTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdEdit = expected
        actual = target.cmdEdit
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdMerge
    '''</summary>
    <TestMethod()> _
    Public Sub cmdMergeTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdMerge = expected
        actual = target.cmdMerge
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdReportCache
    '''</summary>
    <TestMethod()> _
    Public Sub cmdReportCacheTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdReportCache = expected
        actual = target.cmdReportCache
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdVerify
    '''</summary>
    <TestMethod()> _
    Public Sub cmdVerifyTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdVerify = expected
        actual = target.cmdVerify
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblProtocolCnt
    '''</summary>
    <TestMethod()> _
    Public Sub lblProtocolCntTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblProtocolCnt = expected
        actual = target.lblProtocolCnt
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblRunCnt
    '''</summary>
    <TestMethod()> _
    Public Sub lblRunCntTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblRunCnt = expected
        actual = target.lblRunCnt
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstProtocols
    '''</summary>
    <TestMethod()> _
    Public Sub lstProtocolsTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstProtocols = expected
        actual = target.lstProtocols
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for togByteSwap
    '''</summary>
    <TestMethod()> _
    Public Sub togByteSwapTest()
        Dim target As frmRunProtocol = New frmRunProtocol() ' TODO: Initialize to an appropriate value
        Dim expected As CheckBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As CheckBox
        target.togByteSwap = expected
        actual = target.togByteSwap
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub
End Class
