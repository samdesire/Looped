import './usercard.css'

import { Close } from '../assets/IconLibrary';

export const UserCard = (props: { userName: string; userMajor: string; userProfilePhoto: string }) => {
    return (
        <>
            <div className="card-container">
                <Close className='close-btn' />
                <div className="profile-pic-container">
                    <img className='user-profile-photo' src={props.userProfilePhoto} alt={props.userProfilePhoto + '\'s profile picture'} />
                </div>
                <h3 className="user-desc-cta card-item">{props.userName}</h3>
                <p className="user-desc-cta card-item">{props.userMajor}</p>
                <div className="connect-btn user-desc-cta card-item">
                    <p>Connect</p>
                </div>
            </div>
        </>
    );
}