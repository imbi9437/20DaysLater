using DG.Tweening;
using UnityEngine;

namespace Character.Player
{
    //플레이어 이동 및 회전 관련
    public partial class Player
    {
        private const float MoveInputMax = 1f;
        private const float SprintMultiplier = 2f;

        private Sequence _moveSequence;

        private Vector2 _speedRange;
        private Vector2 _rawRange;

        private float _playerSpeed;
        private float _adjustSpeed;
        
        private float _rawSpeed;
        private float _currentSpeed;
        private float _gravityVelocity;

        //플레이어 이동
        private void Move(Vector2 input)
        {
            if (_controller.enabled == false) return;
            
            Vector3 dir = Vector3.ClampMagnitude(new Vector3(input.x, 0, input.y), MoveInputMax);

            float speed = dir.magnitude * _adjustSpeed;
            float inverse = Mathf.InverseLerp(0f, 2f, speed);
            
            _rawSpeed = Mathf.Lerp(_rawRange.x, _rawRange.y, inverse);
            _currentSpeed = Mathf.Lerp(_speedRange.x, _speedRange.y, inverse) * _playerSpeed;
            
            Vector3 moveDir = transform.TransformDirection(dir) * _currentSpeed;
            
            if (_controller.isGrounded) _gravityVelocity = 0;
            else _gravityVelocity += Time.deltaTime * Physics.gravity.y;
            
            moveDir.y = _gravityVelocity;
            
            _controller.Move(moveDir * Time.deltaTime);
            
            _animator.SetFloat(Horizontal, input.x);
            _animator.SetFloat(Vertical, input.y);
            _animator.SetFloat(Speed, _rawSpeed);
        }
        
        //플레이어 달리기
        private void Sprint(bool isSprint)
        {
            _adjustSpeed = isSprint ? SprintMultiplier : 1;
        }
        
        //플레이어 앉기
        private void Crouch(bool isCrouch)
        {
            if (_moveSequence.IsActive()) _moveSequence.Kill();
            _moveSequence = DOTween.Sequence();
            
            var speedTween = DOTween.To(() => _speedRange.y, y => _speedRange.y = y, isCrouch ? 1 : 2, 0.5f);
            var rawMinTween = DOTween.To(() => _rawRange.x, x => _rawRange.x = x, isCrouch ? 1 : 2, 0.5f);
            var rawMaxTween = DOTween.To(() => _rawRange.y, y => _rawRange.y = y, isCrouch ? 1 : 3, 0.5f);
            
            _moveSequence.Join(speedTween);
            _moveSequence.Join(rawMinTween);
            _moveSequence.Join(rawMaxTween);

            _controller.height = isCrouch ? 1.0f : 2.0f;
            _controller.center = new Vector3(0, isCrouch ? 0.5f : 1.0f, 0);
        }

        //플레이어 회전
        private void RotateAim()
        {
            if (aimingTarget == false) return;

            Vector3 dir = aimingTarget.transform.position - transform.position;
            dir.y = 0;
            dir.Normalize();
            
            transform.forward = dir;
        }
    }
}
