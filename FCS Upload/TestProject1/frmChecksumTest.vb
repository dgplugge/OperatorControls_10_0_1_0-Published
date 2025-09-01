Imports System

Imports System.Windows.Forms

Imports System.Xml

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCSUpload



'''<summary>
'''This is a test class for frmChecksumTest and is intended
'''to contain all frmChecksumTest Unit Tests
'''</summary>
<TestClass()> _
Public Class frmChecksumTest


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
    '''A test for frmChecksum Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub frmChecksumConstructorTest()
        Dim target As frmChecksum = New frmChecksum()
        Assert.Inconclusive("TODO: Implement code to verify target")
    End Sub

    '''<summary>
    '''A test for AddNodeToTree
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub AddNodeToTreeTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim node As XmlNode = Nothing ' TODO: Initialize to an appropriate value
        Dim parentnode As TreeNodeCollection = Nothing ' TODO: Initialize to an appropriate value
        Dim expected As TreeNodeCollection = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As TreeNodeCollection
        actual = target.AddNodeToTree(node, parentnode)
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for CreateTreeNodeFromXmlNode
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub CreateTreeNodeFromXmlNodeTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim node As XmlNode = Nothing ' TODO: Initialize to an appropriate value
        Dim expected As TreeNode = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As TreeNode
        actual = target.CreateTreeNodeFromXmlNode(node)
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for Dispose
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub DisposeTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim disposing As Boolean = False ' TODO: Initialize to an appropriate value
        target.Dispose(disposing)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for FillTree
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub FillTreeTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim node As XmlNode = Nothing ' TODO: Initialize to an appropriate value
        Dim parentnode As TreeNodeCollection = Nothing ' TODO: Initialize to an appropriate value
        target.FillTree(node, parentnode)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for InitializeComponent
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub InitializeComponentTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        target.InitializeComponent()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Read_XML
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Read_XMLTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        target.Read_XML()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Files
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_FilesTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Files()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Save
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_SaveTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Save()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_XML
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_XMLTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_XML()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Save_Checksum
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Save_ChecksumTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        target.Save_Checksum()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Select_DragDrop
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Select_DragDropTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As DragEventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.Select_DragDrop(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Select_DragEnter
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Select_DragEnterTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As DragEventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.Select_DragEnter(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdSaveChkSum_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdSaveChkSum_ClickTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdSaveChkSum_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for cmdSelect_Click
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub cmdSelect_ClickTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.cmdSelect_Click(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for frmChecksum_Load
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub frmChecksum_LoadTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.frmChecksum_Load(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lstFiles_SelectedIndexChanged
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub lstFiles_SelectedIndexChangedTest()
        Dim target As frmChecksum_Accessor = New frmChecksum_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.lstFiles_SelectedIndexChanged(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for GroupBox1
    '''</summary>
    <TestMethod()> _
    Public Sub GroupBox1Test()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As GroupBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As GroupBox
        target.GroupBox1 = expected
        actual = target.GroupBox1
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdSaveChkSum
    '''</summary>
    <TestMethod()> _
    Public Sub cmdSaveChkSumTest()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdSaveChkSum = expected
        actual = target.cmdSaveChkSum
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for cmdSelect
    '''</summary>
    <TestMethod()> _
    Public Sub cmdSelectTest()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As Button = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Button
        target.cmdSelect = expected
        actual = target.cmdSelect
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblChecksum
    '''</summary>
    <TestMethod()> _
    Public Sub lblChecksumTest()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblChecksum = expected
        actual = target.lblChecksum
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lblChkFmt
    '''</summary>
    <TestMethod()> _
    Public Sub lblChkFmtTest()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblChkFmt = expected
        actual = target.lblChkFmt
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for lstFiles
    '''</summary>
    <TestMethod()> _
    Public Sub lstFilesTest()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As ComboBox = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As ComboBox
        target.lstFiles = expected
        actual = target.lstFiles
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for tvChkSum
    '''</summary>
    <TestMethod()> _
    Public Sub tvChkSumTest()
        Dim target As frmChecksum = New frmChecksum() ' TODO: Initialize to an appropriate value
        Dim expected As TreeView = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As TreeView
        target.tvChkSum = expected
        actual = target.tvChkSum
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub
End Class
