import './postcard.css'

import { MoreHoriz } from '../assets/IconLibrary';
import { Heart, ChatBubbleEmpty, Repeat, SendDiagonal} from '../assets/IconLibrary';

type PostType = {
    username: string;
    tag: string;
    tagTaxa: string;
    postBody?: string;
    postImgSrc?: string;

    likeCount: number;
    commentCount: number;
    repostCount: number;
    shareCount: number;
    postDateTime: string;

}

export const PostCard = ({username, tag, tagTaxa, postBody, postImgSrc, likeCount, commentCount, repostCount, shareCount, postDateTime}: PostType) => {
    return (
        <div className="post_container">
            <div className="post_head">
                <div>
                    <div className='user_tag'>
                        <h2>{username}</h2>
                        <span style={{backgroundColor: tagTaxa}}>{tag}</span>
                    </div>
                    <p className='post_time'>{postDateTime}</p>
                </div>
                <MoreHoriz />
            </div>
            <div className="post_body">
                <p>{postBody? postBody : ''}</p>
                {postImgSrc? <img src={postImgSrc} /> : ''}
            </div>
            <div className="post_footer">
                <div className="like">
                    <Heart />
                    <span>{likeCount}</span>
                </div>
                <div className="comment">
                    <ChatBubbleEmpty />
                    <span>{commentCount}</span>
                </div>
                <div className="repost">
                    <Repeat />
                    <span>{repostCount}</span>
                </div>
                <div className="share">
                    <SendDiagonal />
                    <span>{shareCount}</span>
                </div>
            </div>
        </div>
    );
}