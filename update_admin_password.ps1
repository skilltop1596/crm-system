$password = "123456"
$hash = [BCrypt.Net.BCrypt]::HashPassword($password)

$sql = "UPDATE TB_SYS_User SET Password = '$hash' WHERE UserName = 'admin'"
sqlcmd -S localhost -d business_management_platform -Q $sql

Write-Host "管理员密码已更新为: $password"