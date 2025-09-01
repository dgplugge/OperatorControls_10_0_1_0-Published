Imports FCS_Classes
Imports HelperClasses
Imports FcsRunServerLibrary
Imports System.IO
Imports System.Xml
Imports FcsUploadView
Imports FcsUploadPresenter

Public Module Upload

    ' dgp rev 8/1/08 
    Public dyn As New Dynamic("Upload")
    Public Local_Exper As String = "G:\FCS Data\Experiments\Depot"
    Public Local_Files As String = "G:\FCS Data\Aria Data"
    Public Store_Exper_Path As String = "G:\Store\Exper"
    Public Store_Files_Path As String = "G:\Store\Files"

    Public FRTObj As FcsRunTracker

    ' use delegates for Repeat
    Public Delegate Sub RemoteEventHandler(ByVal SomeString As String)
    Public Event RemoteEvent As RemoteEventHandler

    Public WebLink As String = "http://flowroot.nci.nih.gov/OpenWiki/ow.asp?FCSUpLoad"

    '    Public objLog As New Logger("FCS Upload")

    Public MasterUpload As New FCS_Classes.FCSUpload
    '    Public MasterProtocol As New FCS_Classes.FCSTable
    ' routine can analyze an Experiment or a Run
    ' And distinguish between the two
    'Public MasterRun As FCS_Classes.FCSRun
    ' Use selected for Upload
    Public Prev_Path As String

    Public Enum FCSType
        Invalid = -1
        [Nothing] = 0
        Experiment = 1
        Run = 2
    End Enum

    Public U_Name As String

    Public objSC As ServiceProcess.ServiceController
    Public ServiceExists As Boolean

    ' dgp rev 8/1/08 Initialize variables
    Private Sub Init()

        FlowStructure.Establish_Flow()
        If (dyn.Exists("ExperimentPath")) Then Local_Exper = dyn.GetSetting("ExperimentPath")
        If (dyn.Exists("FilesPath")) Then Local_Files = dyn.GetSetting("FilesPath")
        If (dyn.Exists("StoreExperiment")) Then Store_Exper_Path = dyn.GetSetting("StoreExperiment")
        If (dyn.Exists("StoreFiles")) Then Store_Files_Path = dyn.GetSetting("StoreFiles")
        ' MasterUpload.StoreRoot = "G:\Store"

    End Sub

    Private mFCSUploadPresenter = Nothing
    Public ReadOnly Property FCSUploadPresenter() As FcsUploadPresenter
        Get
            If mFCSUploadPresenter Is Nothing Then mFCSUploadPresenter = New FcsUploadPresenter
            Return mFCSUploadPresenter
        End Get
    End Property

    ' dgp rev 5/28/09 Upload form


    Public Sub Main()

        'Serializing()

        UnhandledExceptionManager.AddHandler()

        AddHandler FCSUploadPresenter.ManagementEvent, AddressOf FCSUploadPresenterManagementEventHandler

        InstallInfo.Analytics()

        Init()

        If (MasterUpload.Init()) Then
            If (Not MasterUpload.UploadServerOn) Then
                ' dgp rev 8/10/2020                frmServer.ShowDialog()
            End If

            FCSUploadPresenter.OpenUploadForm()

        Else

        End If

    End Sub

    Private Sub FCSUploadPresenterManagementEventHandler()

        '        TestFcsUploadPresenter.OpenForm()

    End Sub

    <System.Serializable()>
    Public Class User
        Public Sub New()
        End Sub

        Public Sub New(ByVal Username As String, ByVal UserId As Integer)
            Name = Username
            ID = UserId
        End Sub

        Public Name As String
        Public ID As Integer
        Public Arr As List(Of String)

    End Class


    Public Sub Serializing()

        Dim Users As List(Of User)
        Users = New List(Of User)

        Dim u As New User
        u.Name = "bob"
        u.ID = 1
        Dim tmp = New List(Of String)
        tmp.Add("Red")
        tmp.Add("Blue")
        u.Arr = tmp
        Users.Add(u)

        u = New User
        u.Name = "bill"
        u.ID = 2
        tmp = New List(Of String)
        tmp.Add("Orange")
        tmp.Add("Green")
        u.Arr = tmp
        Users.Add(u)

        u = New User
        u.Name = "xyzzyxyzzy"
        u.ID = 3
        tmp = New List(Of String)
        tmp.Add("Cian")
        tmp.Add("Magenta")
        u.Arr = tmp
        Users.Add(u)

        Dim sw As New System.IO.StringWriter

        Dim ser As New System.Xml.Serialization.XmlSerializer(GetType(List(Of User)))
        ser.Serialize(sw, Users)

        Debug.WriteLine(sw.ToString)

        Dim sr As New System.IO.StringReader(sw.ToString)
        Dim o = ser.Deserialize(sr)

    End Sub

End Module
