import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { createBrowserRouter, RouterProvider } from 'react-router-dom'

import App from './App.tsx'
import './main.css'

import { Chats } from './pages/Chats/Chats.tsx'
import { Clubs } from './pages/Clubs/Clubs.tsx'
import { Post } from './pages/Post/Post.tsx'
import { Profile } from './pages/Profile/Profile.tsx'
import { StudyGroups } from './pages/StudyGroups/StudyGroups.tsx'
import { NotFoundPage } from './pages/NotFoundPage.tsx'
import { Layout } from './components/Layout.tsx'

const router = createBrowserRouter([
  {
    path: '/',
    element: <Layout />,
    errorElement: <NotFoundPage />,
    children: [
      { index: true, element: <App /> }, // Renders at the parent route's path ("/")
      { path: 'chats', element: <Chats /> },
      { path: 'clubs', element: <Clubs /> },
      { path: 'studygroups', element: <StudyGroups />},
      { path: 'post', element: <Post /> },
      { path: 'user-profile', element: <Profile />}
    ],
  },
  // Other routes that don't use the RootLayout can be added here
]);

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <RouterProvider router={router} />
  </StrictMode>,
)
