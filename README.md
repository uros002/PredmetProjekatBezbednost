# WCF Service Management System

A production-ready, enterprise-grade WCF service management platform featuring dynamic service orchestration, military-grade security, and zero-downtime high availability. The system enables authorized users to dynamically create, manage, and monitor WCF service endpoints while maintaining strict security controls through certificate-based authentication, AES-256 encryption, role-based access control, and comprehensive audit logging.

## 🎯 What This System Does

This application allows administrators to **dynamically start and stop WCF services** on custom IP addresses, ports, and protocols through a secure client interface. Think of it as a "service launcher on demand" - instead of hardcoding service endpoints, users can create them at runtime while the system ensures security through blacklisting, authentication, encryption, and attack prevention.

### Real-World Use Case
Imagine a corporate environment where different departments need isolated WCF services for testing or production. Rather than manually configuring each service, administrators can:
- Launch a service on `net.tcp://10.0.1.50:8080` for the Finance team
- Start another on `net.tcp://10.0.2.100:9090` for the HR department  
- Block malicious IPs/ports through the blacklist
- Monitor all activities through comprehensive audit logs
- Ensure zero downtime with automatic primary-to-secondary server failover

### Key Capabilities at a Glance

**Security First**: Every communication is encrypted (AES-256), authenticated (X.509 certificates), and authorized (role-based permissions). The system detects and blocks DOS attacks automatically, maintaining a blacklist of prohibited IPs, ports, and protocols.

**High Availability**: Primary-secondary server architecture with automatic failover. If the primary server fails, clients seamlessly switch to the secondary server without manual intervention. Data replicates every 10 seconds to keep both servers synchronized.

**Complete Audit Trail**: Every action—from successful connections to failed service attempts—is logged with user attribution, timestamp, and event details. Perfect for compliance and security monitoring.

**Enterprise-Ready**: Built on Windows Communication Foundation (WCF) with transport-level security, Windows authentication integration, and professional error handling.

## Table of Contents
- [Features](#features)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [User Setup](#user-setup)
- [Certificate Configuration](#certificate-configuration)
- [Project Setup](#project-setup)
- [Running the Application](#running-the-application)
- [System Components](#system-components)
- [Security Features](#security-features)
- [Troubleshooting](#troubleshooting)

---

## Features

### Core Functionality
- **Dynamic Service Management**: Start and stop WCF services dynamically with custom IP, port, and protocol
- **Blacklist Management**: Control access based on IP addresses, ports, and protocols
- **High Availability**: Primary/secondary server architecture with automatic failover
- **Real-time Replication**: Automatic data synchronization between primary and secondary servers
- **DOS Attack Detection**: Built-in monitoring and prevention system
- **Comprehensive Audit Logging**: All security events are logged and tracked

### Security
- **Certificate-based Authentication**: X.509 certificate validation for secure communication
- **AES-256 Encryption**: Session-based encryption for sensitive data transmission
- **Role-based Authorization**: Custom authorization policies with granular permissions
- **Transport-level Security**: Encrypted and signed messages using Windows authentication

---

## Architecture

### System Components

```
┌─────────────────┐
│     Client      │
│  (wcfClient/    │
│ wcfSpecialClient)│
└────────┬────────┘
         │
         ├──────────────────────┬──────────────────────┐
         │                      │                      │
┌────────▼────────┐    ┌────────▼────────┐    ┌──────▼──────┐
│ Primary Server  │◄───┤Secondary Server │    │    Audit    │
│   (Port 9999)   │Rep.│   (Port 9998)   │    │(Port 8082)  │
└─────────────────┘    └─────────────────┘    └─────────────┘
         │                      │
         └──────────┬───────────┘
                    │
            ┌───────▼────────┐
            │ Blacklist File │
            │  (Replicated)  │
            └────────────────┘
```

### Project Structure
- **Client**: User interface for service management operations
- **Service**: Primary and secondary server implementations
- **Audit**: Security event logging and DOS attack detection
- **Common**: Shared interfaces, models, and utilities
- **Manager**: Certificate and security management

---

## Prerequisites

- **.NET Framework 4.x** or higher
- **Windows Operating System** (for Windows authentication)
- **Administrator privileges** for certificate and user management
- **PowerShell** (for event log setup)

---

## User Setup

Create the following Windows user accounts:

| Username         | Password | Groups | Purpose                        |
|------------------|----------|--------|--------------------------------|
| `wcfAudit`       | `1234`   | -      | Runs the Audit service         |
| `wcfService`     | `1234`   | Admin  | Runs the Service (Primary/Secondary) |
| `wcfClient`      | `1234`   | Client | Standard client with limited permissions |
| `wcfSpecialClient` | `1234` | Admin  | Admin client with full permissions |

### Creating Users via PowerShell

```powershell
# Run as Administrator
$password = ConvertTo-SecureString "1234" -AsPlainText -Force

New-LocalUser "wcfAudit" -Password $password -FullName "WCF Audit User" -Description "Audit Service Account"
New-LocalUser "wcfService" -Password $password -FullName "WCF Service User" -Description "Service Account"
New-LocalUser "wcfClient" -Password $password -FullName "WCF Client User" -Description "Client Account"
New-LocalUser "wcfSpecialClient" -Password $password -FullName "WCF Special Client" -Description "Admin Client Account"

# Add to groups
Add-LocalGroupMember -Group "Admin" -Member "wcfService"
Add-LocalGroupMember -Group "Admin" -Member "wcfSpecialClient"
Add-LocalGroupMember -Group "Client" -Member "wcfClient"
```

### Role Permissions

**Admin Group:**
- `ExchangeSessionKey`: Establish sessions
- `RunService`: Start services
- `ModifyBlacklist`: Add/remove blacklist entries

**Client Group:**
- `ExchangeSessionKey`: Establish sessions
- `RunService`: Start services

---

## Certificate Configuration

### Required Certificates

The system requires X.509 certificates for secure communication:

1. **Service Certificates**: For `wcfService` identity
2. **Client Certificates**: For `wcfClient` and `wcfSpecialClient`
3. **Audit Certificate**: For `wcfAudit` (named `wcfAudit`)

### Certificate Locations

- **Service Certificates**: `LocalMachine\My`
- **Trusted Certificates**: `LocalMachine\TrustedPeople`

### Certificate Validation Rules

- **Client Side**: Certificates must not be self-signed
- **Service Side**: Client and service certificates must have the same issuer
- **Revocation Check**: Disabled (set to `NoCheck`)

---

## Project Setup

### 1. Clone or Extract the Project

```bash
git clone <repository-url>
cd WCF-Service-Management
```

### 2. Configure Event Logging

Run PowerShell as **Administrator**:

```powershell
New-EventLog -LogName "MyOIBLogs" -Source "Audit"
```

**Alternative (Registry Method):**

If the PowerShell command fails:

1. Open **Registry Editor** (`regedit`)
2. Navigate to:
   ```
   Computer\HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\EventLog\MyOIBLogs
   ```
3. Create a new Key named `Audit`
4. Inside the `Audit` key, create a new **String Value**:
   - **Name**: `EventMessageFile`
   - **Value**: `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\EventLogMessages.dll`

### 3. Configure Blacklist File

Ensure the `blacklist.txt` file exists in the Service project directory. The system will create it automatically if it doesn't exist, but you can pre-populate it:

```
# blacklist.txt format
ip:192.168.1.100
port:8080
protocol:HTTP
```

### 4. Build the Solution

Open the solution in Visual Studio and build all projects:

```
Build → Build Solution (Ctrl+Shift+B)
```

---

## Running the Application

### Execution Order

**IMPORTANT**: Projects must be started in this specific order:

1. **Audit** (as `wcfAudit`)
2. **Service** (as `wcfService`)
3. **Client** (as `wcfClient` or `wcfSpecialClient`)

### Starting the Audit Service

1. Right-click the `Audit` project → **Properties**
2. Go to **Debug** tab
3. Enable **Start external program** and run as `wcfAudit`
4. Or use `runas`:
   ```cmd
   runas /user:wcfAudit "path\to\Audit.exe"
   ```

### Starting the Primary Service

```cmd
runas /user:wcfService "path\to\Service.exe"
```

The service will start on port **9999** as the **PRIMARY** server and begin replication.

### Starting the Secondary Service (Optional)

For high availability, start a secondary server:

```cmd
runas /user:wcfService "path\to\Service.exe secondary"
```

The secondary server will start on port **9998** and receive replicated data from the primary.

### Starting the Client

```cmd
# Standard client (limited permissions)
runas /user:wcfClient "path\to\Client.exe"

# Admin client (full permissions)
runas /user:wcfSpecialClient "path\to\Client.exe"
```

---

## System Components

### Client Operations Menu

When the client starts, you'll see:

```
===== Meni (with High Availability) =====
1. Connect
2. Run Service
3. Stop Service
4. Add to BlackList
5. Remove from BlackList
6. Read from BlackList
7. Test Server Status
8. Exit
```

### Operation Details

#### 1. Connect
Establishes a session with the server and receives a session ID for encrypted communication.

#### 2. Run Service
Creates a new WCF service endpoint dynamically:
- **Input**: IP address, port, protocol
- **Validation**: Checks against blacklist
- **Encryption**: All parameters encrypted with AES-256
- **Result**: Service endpoint created at `net.{protocol}://{ip}:{port}/TestService`

#### 3. Stop Service
Closes an existing service endpoint:
- **Input**: IP address, port, protocol
- **Result**: Service endpoint removed

#### 4. Add to BlackList (Admin Only)
Adds entries to the blacklist:
- IP addresses
- Ports
- Protocols

#### 5. Remove from BlackList (Admin Only)
Removes entries from the blacklist.

#### 6. Read from BlackList (Admin Only)
Displays all current blacklist entries.

#### 7. Test Server Status
Checks connection to primary/secondary server and displays current server status.

---

## Security Features

### AES-256 Encryption

All service parameters (IP, port, protocol) are encrypted using AES-256 with:
- **Key Derivation**: SHA-256 hash of session ID
- **Mode**: CBC (Cipher Block Chaining)
- **IV**: Randomly generated per encryption, prepended to ciphertext

### DOS Attack Detection

The system monitors failed service run attempts:

- **Threshold**: 2 failed attempts within 160 seconds
- **Action**: User logged and counter reset
- **Monitoring**: Automatic tracking via `DOSDetector` class
- **Logging**: All DOS attacks logged to audit system

### Audit Events

All security-relevant events are logged:

| Event Code | Event Type              | Trigger                           |
|------------|-------------------------|-----------------------------------|
| 0          | RunServiceSuccess       | Service started successfully      |
| 1          | RunServiceFailed        | Service start failed              |
| 2          | DOSAttackDetected       | DOS attack threshold exceeded     |
| 3          | ChangedBlacklistFile    | Unauthorized blacklist modification |
| 4          | ConnectionSuccess       | Client connected successfully     |
| 5          | StopServiceSuccess      | Service stopped successfully      |

### Blacklist Management

The blacklist prevents services from running on restricted:
- **IP Addresses**: Block specific IPs
- **Ports**: Block specific ports
- **Protocols**: Block specific protocols (TCP, HTTP, etc.)

Changes to the blacklist are:
1. Validated for proper format
2. Saved to `blacklist.txt`
3. Replicated to secondary server (every 10 seconds)
4. Monitored for unauthorized changes

---

## High Availability & Replication

### Automatic Failover

The client automatically switches to the secondary server if:
- Primary server is unreachable
- Primary server throws an exception
- Connection timeout occurs

**Failover Process:**
1. Client attempts operation on primary (port 9999)
2. If failure detected, switches to secondary (port 9998)
3. All subsequent operations use secondary server
4. Client displays current server status

### Data Replication

The primary server replicates data to secondary every **10 seconds**:

**Replicated Data:**
- Blacklist entries (IPs, ports, protocols)
- Service host addresses
- Timestamp of replication

**Replication Protocol:**
- Uses `IReplication` WCF service on port 9997
- Windows authentication with transport security
- Thread-safe with locking mechanisms

---

## Troubleshooting

### Common Issues

#### 1. "Certificate is not from the valid issuer"

**Solution**: Ensure all certificates have the same issuer. Check certificate store:

```powershell
Get-ChildItem Cert:\LocalMachine\My
Get-ChildItem Cert:\LocalMachine\TrustedPeople
```

#### 2. "Access Denied" when running operations

**Solution**: Verify user group memberships and role permissions in `RolesConfigFile.resx`.

#### 3. Audit Service Fails to Start

**Error**: Event log source not found

**Solution**: Run the PowerShell command or registry fix (see [Project Setup](#project-setup))

#### 4. "Failed to establish session"

**Causes:**
- Audit service not running
- Certificate validation failure
- User not in required group

**Solution**: 
1. Verify Audit service is running
2. Check certificates
3. Verify user group membership

#### 5. Replication Failures

**Symptoms**: Secondary server not receiving updates

**Solution**:
- Ensure both servers are running
- Check port 9997 is not blocked by firewall
- Verify Windows authentication is working

#### 6. Blacklist File Corruption

**Behavior**: Service stops accepting connections

**Solution**:
- Check audit logs for `ChangedBlacklistFile` event
- Restore `blacklist.txt` from backup
- Restart the service

### Logging and Diagnostics

**Event Viewer Logs:**
- Open Event Viewer
- Navigate to: `Applications and Services Logs → MyOIBLogs`
- Filter by Source: `Audit`

**Console Output:**
All three projects output diagnostic information to console:
- Connection status
- Service operations
- Replication status
- Error messages

---

## Configuration Files

### RolesConfigFile.resx

Defines role-to-permission mappings:

```xml
<data name="Admin" xml:space="preserve">
  <value>ExchangeSessionKey,RunService,ModifyBlacklist</value>
</data>
<data name="Client" xml:space="preserve">
  <value>ExchangeSessionKey,RunService</value>
</data>
```

### AuditEventFile.resx

Defines audit event messages for logging.

---

## API Reference

### IServiceManagement Interface

```csharp
// Establish session and get session ID
string Connect(string userName)

// Start a new service endpoint
bool RunService(string encryptedIp, string encryptedPort, 
                string encryptedProtocol, string userName)

// Stop an existing service endpoint
bool StopService(string encryptedIp, string encryptedPort, 
                 string encryptedProtocol, string userName)

// Add item to blacklist (Admin only)
void AddItemToBlacklist(string type, string value)

// Remove item from blacklist (Admin only)
void RemoveFromBlacklist(string type, string value)

// Read blacklist contents (Admin only)
string ReadFromBlacklist()
```

### IReplication Interface

```csharp
// Check if replication service is alive
bool IsAlive()

// Synchronize data from primary to secondary
bool SyncData(ReplicationData data)
```

### IAudit Interface

```csharp
// Log security event
void LogEvent(int eventCode, string userName)
```


