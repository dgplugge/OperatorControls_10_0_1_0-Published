Public Class IsilonTransferQueue

	Public Property Checksum As String
	Public Property NihUser As String
	Public Property Rxxxxx As String
	Public Property Machine As String
	Public Property ExperDate As DateTime
	Public Property YYYYMMDD As String
	Public Property ExperSize As Double
	Public Property SourcePath As String
	Public Property TargetPath As String

	Sub New(ByVal Checksum_ As String, ByVal NihUser_ As String, ByVal Rxxxxx_ As String, ByVal Machine_ As String, ByVal ExperDate_ As DateTime, ByVal YYYYMMDD_ As String, ByVal ExperSize_ As Double, ByVal SourcePath_ As String, ByVal TargetPath_ As String)
		Me.Checksum = Checksum_
		Me.NihUser = NihUser_
		Me.Rxxxxx = Rxxxxx_
		Me.Machine = Machine_
		Me.ExperDate = ExperDate_
		Me.YYYYMMDD = YYYYMMDD_
		Me.ExperSize = ExperSize_
		Me.SourcePath = SourcePath_.Trim
		Me.TargetPath = TargetPath_.Trim
	End Sub
End Class