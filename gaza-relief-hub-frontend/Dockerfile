# المرحلة 1 - البناء
FROM node:20-alpine AS build
WORKDIR /app

# تثبيت المكتبات
COPY package*.json ./
RUN npm install

# نسخ الكود وبناؤه
COPY . .
RUN npm run build

# المرحلة 2 - Nginx للنشر
FROM nginx:alpine AS final

# نسخ ملفات البناء
COPY --from=build /app/dist /usr/share/nginx/html

# إعداد Nginx للـ React Router
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]