' Name:     VerInfo
' Author:   Donald G Plugge
' Date:     3/8/2012
' Purpose:  PC Versioning Info
Imports System.Deployment.Application
Imports System.Windows.Forms
Imports Microsoft.Build.Tasks.Deployment.ManifestUtilities

Public Class VerInfo

    Private Shared mMyAss As System.Reflection.Assembly = Nothing
    Private Shared mMyGUID As Guid

    ' dgp rev 3/30/2011 
    Public Shared ReadOnly Property GetGUID() As String
        Get
            If mMyAss Is Nothing Then
                mMyAss = System.Reflection.Assembly.GetExecutingAssembly
                mMyGUID = mMyAss.ManifestModule.ModuleVersionId
            End If
            Return mMyGUID.ToString
        End Get
    End Property

    Private Shared mVerDeployed = Nothing
    Private Shared mFullVer As Version

    ' dgp rev 3/30/2011 
    Public Shared ReadOnly Property GetVersion() As String
        Get
            If mVerDeployed Is Nothing Then
                If (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed) Then
                    mFullVer = Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion
                Else
                    mFullVer = My.Application.Info.Version
                End If
                mVerDeployed = mFullVer.Major.ToString
                mVerDeployed = mVerDeployed + "." + mFullVer.Minor.ToString
                mVerDeployed = mVerDeployed + "." + mFullVer.Revision.ToString
            End If
            Return mVerDeployed

        End Get

    End Property

    Private Shared mManifest = Nothing
    ' dgp rev 1/30/2012


    Private Shared Sub ReadManifest()

        mAssemblyIdentityName = My.Application.Info.AssemblyName
        mAssemblyIdentityVersion = My.Application.Info.Version
        Dim path = System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath.ToString)
        Try
            mManifest = ManifestReader.ReadManifest(String.Format("{0}.exe.manifest", path), True)
            mAssemblyFullInfo = String.Format("{0} {1}", mManifest.AssemblyIdentity.Name, mManifest.AssemblyIdentity.Version)
            mAssemblyIdentityName = mManifest.AssemblyIdentity.Name
            mAssemblyIdentityVersion = mManifest.AssemblyIdentity.Version
        Catch ex As Exception
            mAssemblyFullInfo = String.Format("No Manifest for {0}", path)
        End Try

    End Sub

    Private Shared mAssemblyFullInfo = Nothing
    Private Shared mAssemblyIdentityName = Nothing
    Private Shared mAssemblyIdentityVersion = Nothing
    Public Shared ReadOnly Property AssemblyFullInfo As String
        Get
            If mAssemblyFullInfo Is Nothing Then ReadManifest()
            Return mAssemblyFullInfo
        End Get
    End Property

    Public Shared ReadOnly Property AssemblyIdentityName As String
        Get
            If mAssemblyIdentityName Is Nothing Then ReadManifest()
            Return mAssemblyIdentityName
        End Get
    End Property

    Public Shared ReadOnly Property AssemblyIdentityVersion As String
        Get
            If mAssemblyIdentityVersion Is Nothing Then ReadManifest()
            Return mAssemblyIdentityVersion
        End Get
    End Property

    Private Shared mAssemblyName = Nothing
    Public Shared ReadOnly Property AssemblyName As String
        Get
            Dim path = System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath.ToString)
            mAssemblyName = My.Application.Info.AssemblyName
            If (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed) Then
                If mManifest Is Nothing Then
                    Try
                        mManifest = ManifestReader.ReadManifest(String.Format("{0}.exe.manifest", path), True)
                        mAssemblyName = mManifest.AssemblyIdentity.Name
                    Catch ex As Exception
                        mAssemblyName = My.Application.Info.AssemblyName
                    End Try
                End If
            End If
            Return mAssemblyName
        End Get
    End Property

    Public Shared ReadOnly Property AssemblyVersion As String
        Get
            Dim path = System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath.ToString)
            If mManifest Is Nothing Then
                Try
                    mManifest = ManifestReader.ReadManifest(String.Format("{0}.exe.manifest", path), True)
                    Return mManifest.AssemblyIdentity.Version
                Catch ex As Exception
                    Return String.Format("No Manifest for {0}", path)
                End Try
            End If
            Return mManifest.AssemblyIdentity.Version
        End Get
    End Property

    Public Shared ReadOnly Property Manifest() As Manifest

        Get
            If mManifest Is Nothing Then
                Try
                    mManifest = ManifestReader.ReadManifest(String.Format("{0}.exe.manifest", System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath.ToString)), True)
                Catch ex As Exception

                End Try
            End If

            Return mManifest
        End Get

    End Property


End Class
