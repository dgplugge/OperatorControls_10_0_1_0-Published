Public Class IsilonTransferLog

	Public Property IsilonPath As String
	Public Property TransferStart As DateTime
	Public Property TransferStop As DateTime
	Public Property TransferDuration As Integer
	Public Property TransferSize As Integer
	Public Property TransferChecksum As String
	Public Property Machine As String
	Public Property NciUser As String
	Public Property Rxxxxx As String
	Public Property ExperDate As DateTime

	Sub New(ByVal IsilonPath_ As String, ByVal TransferStart_ As DateTime, ByVal TransferStop_ As DateTime, ByVal TransferDuration_ As Integer, ByVal TransferSize_ As Integer, ByVal TransferChecksum_ As String, ByVal Machine_ As String, ByVal NciUser_ As String, ByVal Rxxxxx_ As String, ByVal ExperDate_ As DateTime)
		Me.IsilonPath = IsilonPath_
		Me.TransferStart = TransferStart_
		Me.TransferStop = TransferStop_
		Me.TransferDuration = TransferDuration_
		Me.TransferSize = TransferSize_
		Me.TransferChecksum = TransferChecksum_
		Me.Machine = Machine_
		Me.NciUser = NciUser_
		Me.Rxxxxx = Rxxxxx_
		Me.ExperDate = ExperDate_
	End Sub
End Class