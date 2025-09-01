' Name:     FlowServer
' Author:   Donald G Plugge
' Date:     11/14/08
' Purpose:  Class for interacting with the NCI-01855598.nih.gov Flow Lab Server

Imports System.IO
Imports HelperClasses
Imports System.Management
Imports System.Xml.Linq

Public Class FlowServer

    Private Shared mLoggingOn As Boolean = False
    Private Shared mLogWriter As StreamWriter

    Public Shared Sub CloseLog()

        If mLoggingOn Then
            mLoggingOn = False
            mLogWriter.Close()
        End If

    End Sub

    Private Shared mExperXMLShare As String = "ExperXMLShare"
    Public Shared ReadOnly Property ExperXMLShare
        Get
            Return mExperXMLShare
        End Get
    End Property

    Private Shared mFlowServer As String = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload
    Public Shared ReadOnly Property FlowServer() As String
        Get
            Return mFlowServer
        End Get
    End Property

    Private Shared mServerOn = Nothing
    Public Shared Function Server_Up() As Boolean

        If mServerOn Is Nothing Then mServerOn = System.IO.Directory.Exists(FlowServer)
        Return mServerOn

    End Function




End Class
