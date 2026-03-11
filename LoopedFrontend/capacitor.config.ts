import type { CapacitorConfig } from '@capacitor/cli';

const config: CapacitorConfig = {
  appId: 'com.looped',
  appName: 'looped',
  webDir: 'dist',
  server: {
    // These are used when hot reloading. You must change it to be your LAN IP. See output of vite --host.
    url: 'http://192.168.111.25:5173/',
    cleartext: true,
  },
};

export default config;
