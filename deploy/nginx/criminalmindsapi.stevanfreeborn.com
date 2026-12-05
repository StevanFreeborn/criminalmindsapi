# Install on VPS at /etc/nginx/sites-available/criminalmindsapi.stevanfreeborn.com
# Then:
#   sudo ln -s /etc/nginx/sites-available/criminalmindsapi.stevanfreeborn.com /etc/nginx/sites-enabled/
#   sudo nginx -t && sudo systemctl reload nginx
#   sudo certbot --nginx -d criminalmindsapi.stevanfreeborn.com

server {
    listen 80;
    listen [::]:80;
    server_name criminalmindsapi.stevanfreeborn.com;

    location / {
        proxy_pass http://127.0.0.1:5180;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
