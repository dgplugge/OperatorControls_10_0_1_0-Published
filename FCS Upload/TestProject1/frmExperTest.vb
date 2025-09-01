Imports System

Imports System.Windows.Forms

Imports System.Xml

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports FCSUpload



'''<summary>
'''This is a test class for frmExperTest and is intended
'''to contain all frmExperTest Unit Tests
'''</summary>
<TestClass()> _
Public Class frmExperTest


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
    '''A test for frmExper Constructor
    '''</summary>
    <TestMethod()> _
    Public Sub frmExperConstructorTest()
        Dim target As frmExper = New frmExper()
        Assert.Inconclusive("TODO: Implement code to verify target")
    End Sub

    '''<summary>
    '''A test for AddNodeToTree
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub AddNodeToTreeTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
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
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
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
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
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
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        Dim node As XmlNode = Nothing ' TODO: Initialize to an appropriate value
        Dim parentnode As TreeNodeCollection = Nothing ' TODO: Initialize to an appropriate value
        target.FillTree(node, parentnode)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Form1_Load
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Form1_LoadTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        Dim sender As Object = Nothing ' TODO: Initialize to an appropriate value
        Dim e As EventArgs = Nothing ' TODO: Initialize to an appropriate value
        target.Form1_Load(sender, e)
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Get_Server
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Get_ServerTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        target.Get_Server()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Init
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub InitTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        target.Init()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for InitializeComponent
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub InitializeComponentTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        target.InitializeComponent()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Read_Checksum
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Read_ChecksumTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        target.Read_Checksum()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_Server
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_ServerTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_Server()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for Reflect_XML
    '''</summary>
    <TestMethod(), _
     DeploymentItem("FCSUpload.exe")> _
    Public Sub Reflect_XMLTest()
        Dim target As frmExper_Accessor = New frmExper_Accessor() ' TODO: Initialize to an appropriate value
        target.Reflect_XML()
        Assert.Inconclusive("A method that does not return a value cannot be verified.")
    End Sub

    '''<summary>
    '''A test for lblInfo
    '''</summary>
    <TestMethod()> _
    Public Sub lblInfoTest()
        Dim target As frmExper = New frmExper() ' TODO: Initialize to an appropriate value
        Dim expected As Label = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As Label
        target.lblInfo = expected
        actual = target.lblInfo
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for tvChecksum
    '''</summary>
    <TestMethod()> _
    Public Sub tvChecksumTest()
        Dim target As frmExper = New frmExper() ' TODO: Initialize to an appropriate value
        Dim expected As TreeView = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As TreeView
        target.tvChecksum = expected
        actual = target.tvChecksum
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub

    '''<summary>
    '''A test for tvExperiment
    '''</summary>
    <TestMethod()> _
    Public Sub tvExperimentTest()
        Dim target As frmExper = New frmExper() ' TODO: Initialize to an appropriate value
        Dim expected As TreeView = Nothing ' TODO: Initialize to an appropriate value
        Dim actual As TreeView
        target.tvExperiment = expected
        actual = target.tvExperiment
        Assert.AreEqual(expected, actual)
        Assert.Inconclusive("Verify the correctness of this test method.")
    End Sub
End Class
