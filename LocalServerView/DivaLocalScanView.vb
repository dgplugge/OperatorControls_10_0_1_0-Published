Public Class DivaLocalScanView

    Private mForm As frmDivaLocalScan
    Public Property Form() As frmDivaLocalScan
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDivaLocalScan)
            mForm = value
        End Set
    End Property

    Public Property Computer As String
    Public Property CurrentDrive As String
    Public Property DriveList As List(Of String)
    Public Property Status As String
    Public Property DivaPath As String
    Public Property EnableRecordFlag As Boolean
    Public Property EnableAbortFlag As Boolean
    Public Property DivaPathList As List(Of String)
    Public Property NullList As List(Of String)
    Public Property ReadXmlFlag As Boolean = False
    Public Property RecordFlag As Boolean = False

    Private mCalcChecksumFlag As Boolean = True
    Public Property CalcChecksumFlag As Boolean
        Get
            Return mCalcChecksumFlag
        End Get
        Set(value As Boolean)
            mCalcChecksumFlag = value
        End Set
    End Property
    Public Property ChksumFlag As Boolean = False
    Public Property DivaFlag As Boolean = False
    Public Property LoadingFlag As Boolean
    Public Property RecordChecksumFlag As Boolean
    Public Property UNCPathRoot As String

    Public Sub New()

        mForm = New frmDivaLocalScan(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ScanDriveEvent()
    Friend Sub TriggerScanDriveEvent()

        RaiseEvent ScanDriveEvent()

    End Sub

    Public Event RecordPathOnlyEvent()
    Friend Sub TriggerRecordPathOnlyEvent()

        RaiseEvent RecordPathOnlyEvent()

    End Sub

    Public Event AbortEvent()
    Friend Sub TriggerAbortEvent()

        RaiseEvent AbortEvent()

    End Sub

    Public Event DriveEvent()
    Friend Sub TriggerDriveEvent()

        RaiseEvent DriveEvent()

    End Sub

    Public Event ReadXmlEvent()
    Friend Sub TriggerReadXmlEvent()

        RaiseEvent ReadXmlEvent()

    End Sub

    Public Event RecordInfoEvent()
    Friend Sub TriggerRecordInfoEvent()

        RaiseEvent RecordInfoEvent()

    End Sub

    Public Event CalcChecksumEvent()
    Friend Sub TriggerCalcChecksumEvent()

        RaiseEvent CalcChecksumEvent

    End Sub

    Public Event RecordChecksumEvent()
    Friend Sub TriggerRecordChecksumEvent()

        RaiseEvent RecordChecksumEvent()

    End Sub

    Friend Sub TriggerChangeListEvent()


    End Sub

    Public Event ScanUNCEvent()
    Friend Sub TriggerScanUNCEvent()

        RaiseEvent ScanUNCEvent()

    End Sub

    Public Event RecordUNCEvent()
    Friend Sub TriggerRecordUNCEvent()

        RaiseEvent RecordUNCEvent()

    End Sub
End Class
