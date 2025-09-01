' Name:     Software Usage Tracking
' Author:   Donald G Plugge
' Date:     6/4/2012
' Purpose:  Track the usage of various software packages by user and machine
Imports System.Xml.Linq
Imports HelperClasses

Public Class SoftwareUpgrade

    Private Shared mMessage As String = ""

    ' dgp rev 11/10/2011
    Private Shared mSoftwareUpgradeLogName = Nothing
    Public Shared ReadOnly Property SoftwareUpgradeLogName() As String
        Get
            If (mSoftwareUpgradeLogName Is Nothing) Then mSoftwareUpgradeLogName = String.Format("{0}.xml", "SoftwareUpgrade")
            Return mSoftwareUpgradeLogName
        End Get
    End Property

    '' dgp rev 11/10/2011
    'Public Shared ReadOnly Property SoftwareUpgradeLogFullSpec As String
    '    Get
    '        Return System.IO.Path.Combine(InstallInfo.GlobalLogServerPath, SoftwareUpgradeLogName)
    '    End Get
    'End Property

    Private Shared mLogger As HelperClasses.Logger
    Private Shared Property Logger As HelperClasses.Logger
        Get
            If mLogger Is Nothing Then mLogger = New HelperClasses.Logger("SoftwareUpgrade")
            Return mLogger
        End Get
        Set(value As HelperClasses.Logger)
            mLogger = value
        End Set
    End Property

    ' dgp rev 10/19/2010
    Private Shared Function NewUpgradeLogElement() As XElement

        Try
            NewUpgradeLogElement =
                New XElement("SoftwareUpgrade",
                                  New XElement("Timestamp", New XAttribute("Runtime", DateTime.Now)),
                                  New XElement("Date", Now.Date.ToLongDateString),
                                  New XElement("Software", VerInfo.AssemblyFullInfo),
                                  New XElement("Machine", Environment.MachineName),
                                  New XElement("User", Environment.UserName))

        Catch ex As Exception
            mMessage = ex.Message
            NewUpgradeLogElement =
                New XElement("SoftwareUpgrade",
                                  New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                  New XElement("Error", ex.Message),
                                  New XElement("Date", Now.Date.ToLongDateString),
                                  New XElement("Machine", Environment.MachineName),
                                  New XElement("User", Environment.UserName))
        End Try

    End Function

    'Private Shared mSoftwareUpgradeXElement As XElement
    'Public Shared ReadOnly Property SoftwareUpgradeXElement As XElement
    '    Get
    '        Try
    '            If System.IO.File.Exists(SoftwareUpgradeLogFullSpec) Then
    '                mSoftwareUpgradeXElement = XElement.Load(SoftwareUpgradeLogFullSpec)
    '            Else
    '                mSoftwareUpgradeXElement = New XElement("Packages", NewUpgradeLogElement)
    '            End If
    '        Catch ex As Exception

    '        End Try

    '        Return mSoftwareUpgradeXElement
    '    End Get
    'End Property

    Private Shared mSoftwareUpgradeLogTableAdapter = Nothing
    Public Shared ReadOnly Property SoftwareUpgradeLogTableAdapter() As SoftwareDatabase.SoftwareLogDataSetTableAdapters.SoftwareUpgradeLogTableAdapter
        Get
            If mSoftwareUpgradeLogTableAdapter Is Nothing Then mSoftwareUpgradeLogTableAdapter = New SoftwareDatabase.SoftwareLogDataSetTableAdapters.SoftwareUpgradeLogTableAdapter
            Return mSoftwareUpgradeLogTableAdapter
        End Get
    End Property

    ' dgp rev 5/31/2011
    Public Shared Function AppendUpgradeLog() As Boolean

        Dim results = (From row In SoftwareUpgradeLogTableAdapter.GetData() Where
                            row.ComputerName = Environment.MachineName And
                            row.NihUser = Environment.UserName And
                            row.AssemblyName = VerInfo.AssemblyIdentityName And
                            row.AssemblyVersion = VerInfo.AssemblyIdentityVersion).ToList

        Dim info = results
        Dim cnt = 0
        Try
            cnt = SoftwareUpgradeLogTableAdapter.Insert(Environment.UserName, Environment.MachineName,
                                                VerInfo.AssemblyIdentityName, VerInfo.AssemblyIdentityVersion, Now)

        Catch ex As Exception

        End Try

        Dim info2 = cnt
        'Try

        '    Dim mMainTree As XElement

        '    Logger.Log_Info(String.Format("Software Upgrade {0}", SoftwareUpgradeLogFullSpec))
        '    mMainTree = SoftwareUpgradeXElement
        '    If System.IO.File.Exists(SoftwareUpgradeLogFullSpec) Then
        '        Logger.Log_Info(String.Format("Appending"))
        '        Dim lastEntry As XElement = mMainTree.Element("SoftwareUpgrade")
        '        lastEntry.AddBeforeSelf(NewUpgradeLogElement)
        '    Else
        '        Logger.Log_Info(String.Format("Creating New Log"))
        '    End If
        '    Logger.Log_Info(String.Format("Check global path {0}", InstallInfo.GlobalLogServerPath))
        '    If Utility.Create_Tree(InstallInfo.GlobalLogServerPath) Then
        '        mMainTree.Save(SoftwareUpgradeLogFullSpec)
        '        Logger.Log_Info(String.Format("Successful Append {0}", SoftwareUpgradeLogFullSpec))
        '    Else
        '        Logger.Log_Info(String.Format("{0} Not Found", InstallInfo.GlobalLogServerPath))
        '    End If
        'Catch ex As Exception
        '    Logger.Log_Info(String.Format("Error {0}", ex.Message))
        '    Return False
        'End Try
        Return True

    End Function

End Class
