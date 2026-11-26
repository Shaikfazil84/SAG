FROM node:16-alpine AS my-app-build
WORKDIR /app
COPY . .
RUN pwd
#RUN export NODE_OPTIONS=--openssl-legacy-provider && yarn build && yarn install --prod --ignore-scripts --prefer-offline
RUN npm install --force && npm run build -- --configuration=cloud


FROM nginx:stable-alpine
COPY --from=my-app-build /app/dist/base-template-with-auth /usr/share/nginx/html
RUN rm /etc/nginx/conf.d/default.conf
COPY nginx.conf /etc/nginx/conf.d
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]