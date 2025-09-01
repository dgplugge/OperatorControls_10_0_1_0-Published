Imports Microsoft.VisualBasic.Devices

Public Class OrganizePresenter

    Private mOrganizeView As DVDView.OrganizeView
    Public Property OrganizeView() As DVDView.OrganizeView
        Get
            Return mOrganizeView
        End Get
        Set(ByVal value As DVDView.OrganizeView)
            mOrganizeView = value
        End Set
    End Property

    Public Sub OpenPresenter()

        OrganizeView = New DVDView.OrganizeView
        AddHandler OrganizeView.LoadEvent, AddressOf OrganizeViewLoadEventHandler

        OrganizeView.OpenForm()

    End Sub

    Private mCurrentDivaExperInfo As DivaExperModel.DivaExperInfo
    Public Property CurrentDivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mCurrentDivaExperInfo
        End Get
        Set(ByVal value As DivaExperModel.DivaExperInfo)
            mCurrentDivaExperInfo = value
        End Set
    End Property

    Private mLocalDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalDivaInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
        Get
            If mLocalDivaInfoTableAdapter Is Nothing Then mLocalDivaInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
            Return mLocalDivaInfoTableAdapter
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mDVDSaveSetProcess As DVDOrganizeModel.DVDSaveSetsProcess
    Public Property DVDSaveSetProcess() As DVDOrganizeModel.DVDSaveSetsProcess
        Get
            Return mDVDSaveSetProcess
        End Get
        Set(ByVal value As DVDOrganizeModel.DVDSaveSetsProcess)
            mDVDSaveSetProcess = value
        End Set
    End Property

    Private Sub FindMainRoot()

        Dim fulllist = LocalDivaInfoTableAdapter.GetDataByComputer(Computer).ToList


    End Sub

    Private Sub OrganizeViewLoadEventHandler()

        FindMainRoot()


        DVDSaveSetProcess = New DVDOrganizeModel.DVDSaveSetsProcess
        DVDSaveSetProcess.VerifyUpload()
        Dim info = DVDSaveSetProcess.DVDSaveSetList

    End Sub

End Class
