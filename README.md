# Xampp Control

This is custom Xampp panel. I fixed xampp-control.ini access denied exception on exit (because I don't use xampp-control.ini :)). I also added changing directory for apache (I'm working on few projects, so I want to easily switch between them).

## Instalation
1. Compile project
2. Copy all files to Xampp folder
3. Copy apache/conf/httpd.conf to Xampp root folder and name it httpdTemplate.conf
4. Open httpdTemplate.conf and replace DocumentRoot and Directory value line below to "[HTDOCS_DIRECTORY]"

![httpd before](httpd.jpg "Httpd before")
![httpd after](httpd1.jpg "Httpd after")

5. Start app then start using :)