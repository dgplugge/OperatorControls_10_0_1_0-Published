Public Class DivaTests

    Private mUNCDivaPathTableTableAdapter = Nothing
    Public ReadOnly Property UNCDivaPathTableTableAdapter() As UNCPathDatabase.UNCPathDataSetTableAdapters.UNCDivaPathTableTableAdapter
        Get
            If mUNCDivaPathTableTableAdapter Is Nothing Then mUNCDivaPathTableTableAdapter = New UNCPathDatabase.UNCPathDataSetTableAdapters.UNCDivaPathTableTableAdapter
            Return mUNCDivaPathTableTableAdapter
        End Get
    End Property

    Private mDivaTime As DivaXmlModel.DivaTime
    Public Property DivaTime() As DivaXmlModel.DivaTime
        Get
            Return mDivaTime
        End Get
        Set(ByVal value As DivaXmlModel.DivaTime)
            mDivaTime = value
        End Set
    End Property

    Private mDivaExper As DivaArchiveModel.DivaExper
    Public Property DivaExper() As DivaArchiveModel.DivaExper
        Get
            Return mDivaExper
        End Get
        Set(ByVal value As DivaArchiveModel.DivaExper)
            mDivaExper = value
        End Set
    End Property



    Public Sub DivaTest1()

        Dim info = (From row In UNCDivaPathTableTableAdapter.GetData Where row.ServerName.Trim = "ncifs-eib-p.nci.nih.gov" Select row.UNCDivaPath.Trim).ToList

        DivaTime = New DivaXmlModel.DivaTime(info(0))

        DivaExper = New DivaArchiveModel.DivaExper(info(0))

        Dim info2 = DivaTime.YYYYMMDD
        Dim info3 = DivaTime.SerialNumber

        Dim info5 = DivaTime.DurationSeconds

        Dim info7 = DivaTime.HHMMFormat

        Dim info8 = DivaTime.DivaDate

        Dim info10 = DivaExper.Checksum
        Dim info11 = DivaExper.ChecksumByteArray
        Dim info12 = DivaExper.ExperDiskSpace

        Dim info14 = DivaTime.StartTime
        Dim info15 = DivaTime.EndTime

    End Sub

End Class
