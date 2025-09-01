' Name:     FCS Server Download Routines
' Author:   Donald G Plugge
' Date:     1/26/07
' Purpose:  Class to handle operator downloads to the server

Imports HelperClasses
Imports FCS_Classes
Imports System.Management

Module UploadFCS

    Public Enum FCSType
        Invalid = -1
        [Nothing] = 0
        Experiment = 1
        Run = 2
    End Enum

    Public UserList As New ArrayList
    Public CurUser As String

    Public CurType As FCSType = FCSType.Nothing

    Public objImp As New RunAs_Impersonator
    Public objFCS_File As FCS_Classes.FCS_File
    Public objVMS As VMSAccess

    Public fso As New Scripting.FileSystemObject
    Public Depot_Path As String
    Public Target_Path As String
    Public U_Name As String

    ' server
    Public Run_Root As String = "\upload\FCSRun"
    Public Exper_Root As String = "\Database\FCSExper"
    Public Upload_Root As String
    Public DataServer As String = "nt-eib-10-6b16"

    Public ServerAccount As String
    Public ServerPassword As String
    Public wmiOptions As New ConnectionOptions

    Public ServerOn As Boolean = False

    Public Dyn As New Dynamic("FCSServer")

    ' routine can analyze an Experiment or a Run
    ' And distinguish between the two
    Public objCurRun As FCS_Classes.FCSRun
    Public objExper As FCS_Exper

    Public Last_Drive As String = ""
    Public Flow_Root As String = ""
    Public Depot_Root As String
    Public Depot_Valid As Boolean = False
    Public Depot_Scan As Boolean = False

    ' dgp rev 1/18/07 
    Private Function Check_Server_Access() As Boolean

        If (Dyn.Exists("DataServer")) Then
            DataServer = Dyn.GetSetting("DataServer")
        Else
            DataServer = "NT-EIB-10-6B16"
        End If

        Try
            ServerOn = My.Computer.Network.Ping(DataServer, 1000)
        Catch ex As Exception
            ServerOn = False
        End Try

        If (Not ServerOn) Then
            frmServer.ShowDialog()
        End If

        Return ServerOn

    End Function


    ' dgp rev 6/21/07 Scan for Depot 
    Public Function Find_Depot() As Boolean

        ' dgp rev 7/11/07 only scan once
        Depot_Scan = True

        Dim path As String
        Dim tstdrv As String
        Dim drv As Scripting.Drive
        For Each drv In fso.Drives
            If (drv.DriveLetter <> "A") Then
                If (drv.DriveType = Scripting.DriveTypeConst.Fixed) Then
                    Last_Drive = drv.DriveLetter
                    tstdrv = Last_Drive + ":\FlowRoot"
                    If (fso.FolderExists(tstdrv)) Then
                        Flow_Root = tstdrv
                        tstdrv = fso.BuildPath(tstdrv, "Depot")
                        If (fso.FolderExists(tstdrv)) Then
                            Depot_Root = tstdrv
                            Depot_Valid = True
                        End If
                    End If
                End If
            End If
        Next

        ' dgp rev 6/21/07 Does Depot exist, try to create it
        If (Not Depot_Valid) Then
            If (Flow_Root = "") Then
                Flow_Root = Last_Drive + ":\FlowRoot"
            End If
            path = fso.BuildPath(Flow_Root, "Depot")
            Utility.Create_Tree(path)
        End If

        ' dgp rev 7/11/07 check if depot valid
        If (fso.FolderExists(Depot_Root)) Then
            Depot_Valid = True
            Dyn.PutSetting("Depot", Depot_Root)
        End If

    End Function
    ' dgp rev 6/29/07 Check for Depot
    Public Function Check_Depot() As Boolean

        If (Dyn.Exists("Depot")) Then
            Dim tst As String = Dyn.GetSetting("Depot")
            If (fso.FolderExists(tst)) Then Depot_Root = tst
        Else
            If (Not Depot_Scan) Then
                Find_Depot()
            End If
        End If

        Depot_Valid = (fso.FolderExists(Depot_Root))
        Return (fso.FolderExists(Depot_Root))

    End Function
    ' dgp rev 7/9/07 Initial Program 
    ' check server access and find the data depot
    Public Function Init() As Boolean

        Init = False
        If (Check_Server_Access()) Then
            Return Check_Depot()
        End If

    End Function

    Public Sub Main()

        If (Init()) Then
            Dim objUpload As New frmUpload
            objUpload.ShowDialog()
        Else

        End If

    End Sub

End Module
