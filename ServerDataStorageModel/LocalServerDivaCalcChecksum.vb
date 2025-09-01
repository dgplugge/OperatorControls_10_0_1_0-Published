Public Class LocalServerDivaCalcChecksum

    Private mDivaCalcChecksumList = Nothing
    Public ReadOnly Property DivaCalcChecksumList() As List(Of String)
        Get
            Return mDivaCalcChecksumList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mDivaCalcChecksumList = lst

    End Sub

    Public Event DivaPathEvent(path As String)
    Public Event DivaProcessDoneEvent(cnt As Integer)

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchExperCalcThread()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ExperCalcThread))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mUpdateDivaChecksumList As List(Of DivaRecordChecksumInfo)
    Public Property UpdateDivaChecksumList() As List(Of DivaRecordChecksumInfo)
        Get
            Return mUpdateDivaChecksumList
        End Get
        Set(ByVal value As List(Of DivaRecordChecksumInfo))
            mUpdateDivaChecksumList = value
        End Set
    End Property

    Private mDivaChecksumInfo As DivaXmlModel.DivaChecksumInfo
    Public Property DivaChecksumInfo() As DivaXmlModel.DivaChecksumInfo
        Get
            Return mDivaChecksumInfo
        End Get
        Set(ByVal value As DivaXmlModel.DivaChecksumInfo)
            mDivaChecksumInfo = value
        End Set
    End Property
    Public Sub ExperCalcThread()

        UpdateDivaChecksumList = New List(Of DivaRecordChecksumInfo)
        For Each item In DivaCalcChecksumList
            RaiseEvent DivaPathEvent(item)
            DivaChecksumInfo = New DivaXmlModel.DivaChecksumInfo(item)
            UpdateDivaChecksumList.Add(New DivaRecordChecksumInfo(DivaChecksumInfo.DivaExperPath, DivaChecksumInfo.DivaXMLFiles.Count, DivaChecksumInfo.ExperDiskSpace, DivaChecksumInfo.Checksum))
        Next
        RaiseEvent DivaProcessDoneEvent(UpdateDivaChecksumList.Count)

    End Sub

End Class
