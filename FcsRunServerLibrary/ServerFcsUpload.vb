Imports System.IO
Imports FcsAnalysisLibrary
Imports FCS_Classes

Public Class ServerFcsUpload

    ' dgp rev 6/5/09 Final Run Name on Server
    Private mFinalRunName = Nothing
    Public ReadOnly Property FinalRunName() As Run_Name
        Get
            Return mFinalRunName
        End Get
    End Property



End Class
